using samochreno;
using System.Collections.Generic;
using UnityEngine;

public class GhostTrail : MonoBehaviour
{
    private class TrailInstance
    {
        public bool IsAlive { get; private set; }

        private GameObject instance;
        private SpriteRenderer spriteRenderer;
        private float timeAlive;

        private readonly float lifeTime;
        private readonly Color color;
        private GhostTrail creator;

        public TrailInstance(
            GameObject t_instance, 
            float t_lifeTime, 
            Color t_color, 
            Sprite t_sprite,
            Transform t_transform,
            GhostTrail t_creator
            )
        {
            instance = t_instance;
            creator = t_creator;

            spriteRenderer = t_instance.GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = t_sprite;
            spriteRenderer.color = t_color;
            spriteRenderer.transform.position = t_transform.position;
            spriteRenderer.transform.eulerAngles = t_transform.eulerAngles;
            spriteRenderer.transform.localScale = t_transform.localScale;

            color = t_color;
            timeAlive = 0f;
            IsAlive = true;
            lifeTime = t_lifeTime;
        }

        public void Update()
        {
            if (!IsAlive)
                return;

            timeAlive += Time.deltaTime;

            spriteRenderer.color = new Color(
                r: color.r, 
                g: color.g, 
                b: color.b, 
                a: (1f - (timeAlive / lifeTime)) * creator.TotalOpacity
                );

            if (timeAlive > lifeTime)
                Die();
        }

        public void Die()
        {
            ObjectPooler.Return(Const.TrailInstance, instance);

            instance = null;
            spriteRenderer = null;

            IsAlive = false;
        }
    }

    [SerializeField] private SpriteRenderer spriteToCopy;
    [SerializeField] private float drawFrequency;
    [SerializeField] private float lifeTime;
    [field: SerializeField] public bool IsDrawing { get; set; }
    [field: SerializeField] public float TotalOpacity { get; set; }

    private float lastDrawTime = -999f;
    private List<TrailInstance> trailInstances = new List<TrailInstance>();

    private void Update()
    {
        UpdateOldInstances();
        
        if (IsDrawing)
            CheckNewInstance();

        void CheckNewInstance()
        {
            if (SMath.Distance(lastDrawTime, Time.time) >= drawFrequency)
            {
                trailInstances.Add(new TrailInstance(
                    t_instance: ObjectPooler.Get(Const.TrailInstance, true),
                    t_lifeTime: lifeTime,
                    t_color: spriteToCopy.color,
                    t_sprite: spriteToCopy.sprite,
                    t_transform: spriteToCopy.gameObject.transform,
                    t_creator: this
                    ));

                lastDrawTime = Time.time;
            }
        }

        void UpdateOldInstances()
        {
            List<TrailInstance> deadInstances = new List<TrailInstance>();

            foreach (var instance in trailInstances)
            {
                instance.Update();

                if (!instance.IsAlive)
                    deadInstances.Add(instance);
            }

            for (int i = 0; i < deadInstances.Count; i += 1)
                trailInstances.Remove(deadInstances[i]);
        }
    }

    public void DestroyOldTrail()
    {
        trailInstances.ForEach(x => x.Die());
        trailInstances.Clear();
    }
}
