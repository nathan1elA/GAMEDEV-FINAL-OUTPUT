using UnityEngine;

namespace GravityShift
{
    // Flying guard with a small state machine: Patrol -> Alert -> Chase -> Patrol.
    // It patrols its waypoints, spots the player by line of sight (raycast), pauses to warn, chases a little slower than the
    // player runs, and gives up after losing sight for a few seconds. It steers around walls with sphere casts.
    // No NavMesh on purpose: gravity rotates every surface, and a drone flies in the open space of the tube anyway.
    public class SentryDrone : MonoBehaviour
    {
        enum State { Patrol, Alert, Chase }

        public Vector3[] waypoints;
        public float patrolSpeed = 2.2f;
        public float chaseSpeed = 3.8f;
        public float sightRange = 10f;
        public float alertTime = 0.7f;
        public float loseTime = 3.5f;

        public const float Radius = 0.45f;
        State state;
        int next;
        float stateTimer, lostTimer;
        Transform player;
        public Renderer eye;

        // instantiates the Sentry prefab (or the code-built fallback), then hands it its path and damage data
        public static SentryDrone Spawn(Transform parent, string droneName, Vector3[] path, HazardData data)
        {
            var body = PrefabLibrary.Spawn(c => c.sentry, PrefabFactory.CreateSentry);
            body.name = droneName;
            body.transform.SetParent(parent, false);
            body.transform.position = path[0];
            body.GetComponent<Hazard>().data = data;

            var drone = body.GetComponent<SentryDrone>();
            drone.waypoints = path;
            return drone;
        }

        void Awake()
        {
            if (eye == null)
            {
                var eyeTransform = transform.Find("Eye");
                if (eyeTransform != null) eye = eyeTransform.GetComponent<Renderer>();
            }
        }

        void Update()
        {
            if (waypoints == null || waypoints.Length == 0) return;
            if (player == null && GravityController.Instance != null) player = GravityController.Instance.transform;

            bool sees = player != null && CanSee();
            switch (state)
            {
                case State.Patrol:
                    Move(waypoints[next], patrolSpeed);
                    if ((transform.position - waypoints[next]).sqrMagnitude < 0.25f) next = (next + 1) % waypoints.Length;
                    if (sees)
                    {
                        state = State.Alert;
                        stateTimer = alertTime;
                        AudioManager.Play(Sfx.Denied);
                    }
                    break;

                case State.Alert:
                    Face(player.position - transform.position);
                    stateTimer -= Time.deltaTime;
                    if (!sees) state = State.Patrol;
                    else if (stateTimer <= 0f) { state = State.Chase; lostTimer = 0f; }
                    break;

                case State.Chase:
                    Move(player.position, chaseSpeed);
                    lostTimer = sees ? 0f : lostTimer + Time.deltaTime;
                    if (lostTimer > loseTime) state = State.Patrol;
                    break;
            }

            // calm cyan, alerted yellow, chasing red
            Color c = state == State.Patrol ? new Color(0.2f, 0.9f, 1f) : state == State.Alert ? new Color(1f, 0.85f, 0.2f) : new Color(1f, 0.15f, 0.1f);
            ThemeController.SetColor(eye, c, true);
        }

        bool CanSee()
        {
            Vector3 to = player.position - transform.position;
            float distance = to.magnitude;
            if (distance > sightRange || distance < 0.01f) return distance < 0.01f;
            RaycastHit hit;
            if (Physics.Raycast(transform.position, to / distance, out hit, distance, ~0, QueryTriggerInteraction.Ignore))
                return hit.transform.IsChildOf(player);          // something solid in between blocks the view
            return true;
        }

        void Move(Vector3 target, float speed)
        {
            Vector3 dir = target - transform.position;
            float distance = dir.magnitude;
            if (distance < 0.01f) return;
            dir /= distance;

            RaycastHit hit;
            if (Physics.SphereCast(transform.position, Radius, dir, out hit, Mathf.Min(distance, 1.2f), ~0, QueryTriggerInteraction.Ignore)
                && !(player != null && hit.transform.IsChildOf(player)))
            {
                dir = Vector3.ProjectOnPlane(dir, hit.normal);
                if (dir.sqrMagnitude < 0.0001f) dir = Vector3.Cross(hit.normal, Vector3.up);   // head-on: slide sideways
                dir.Normalize();
            }
            transform.position += dir * speed * Time.deltaTime;
            Face(dir);
        }

        void Face(Vector3 dir)
        {
            if (dir.sqrMagnitude < 0.001f) return;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 8f * Time.deltaTime);
        }
    }
}
