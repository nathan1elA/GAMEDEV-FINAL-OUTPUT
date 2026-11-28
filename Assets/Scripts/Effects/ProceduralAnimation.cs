using UnityEngine;

namespace GravityShift
{
    // small clips made in code (door, button) so there are no animation assets
    public static class ProceduralAnimation
    {
        static AnimationClip NewClip(string clipName)
        {
            var clip = new AnimationClip();
            clip.name = clipName;
            clip.legacy = true;
            clip.wrapMode = WrapMode.Once;
            return clip;
        }

        public static AnimationClip DoorOpen(Vector3 startScale, float duration)
        {
            var clip = NewClip("DoorOpen");
            clip.SetCurve("", typeof(Transform), "localScale.y", AnimationCurve.EaseInOut(0f, startScale.y, duration, 0.01f));
            return clip;
        }

        public static AnimationClip ButtonPress(Vector3 startScale)
        {
            var clip = NewClip("ButtonPress");
            AddSquash(clip, "localScale.x", startScale.x);
            AddSquash(clip, "localScale.y", startScale.y);
            AddSquash(clip, "localScale.z", startScale.z);
            return clip;
        }

        static void AddSquash(AnimationClip clip, string property, float baseValue)
        {
            var curve = new AnimationCurve(
                new Keyframe(0f, baseValue),
                new Keyframe(0.12f, baseValue * 0.6f),
                new Keyframe(0.35f, baseValue));
            clip.SetCurve("", typeof(Transform), property, curve);
        }

        public static void Play(GameObject target, AnimationClip clip)
        {
            var anim = target.GetComponent<Animation>();
            if (anim == null)
            {
                anim = target.AddComponent<Animation>();
                anim.playAutomatically = false;
            }
            anim.AddClip(clip, clip.name);
            anim.Play(clip.name);
        }
    }
}
