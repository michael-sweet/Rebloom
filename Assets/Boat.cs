using UnityEngine;

public class Boat : MonoBehaviour
{
    public static Boat Instance;
    public ParticleSystem WaterParticles;
    private Vector2 Target;
    public bool Arriving = false;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (Arriving)
        {
            if (Target == (Vector2)transform.position || Input.GetKeyDown(KeyCode.Space))
            {
                Arrived();
            }
            else
            {
                transform.position = Vector2.MoveTowards(transform.position, Target, Time.deltaTime * 3);
                Game.Instance.Player.Position = transform.position + new Vector3(-2.15f, 0);
                CameraController.Instance.SetTarget(transform.position);
            }
        }
    }

    public void Arrive()
    {
        Arriving = true;
        WaterParticles.Play();

        Target = Game.Instance.SpawnPoint + new Vector2(0, -1);
        transform.position = Game.Instance.SpawnPoint + new Vector2(-16, -1);

        transform.localScale = Vector3.one;

        CameraController.Instance.SetPositionInstant(transform.position);
        Game.Instance.Player.SetAnimationAction(Character.AnimationActions.Sitting);
        Game.Instance.Player.SetAnimationDirection(Character.AnimationDirections.Right);

        RootUI.Instance.RenderIslandTitle();
    }

    private void Arrived()
    {
        Arriving = false;
        WaterParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        CameraController.Instance.SetPositionInstant(Target);
        Game.Instance.Player.Position = Target;

        transform.position = Target;
        Game.Instance.BoatArrived();
        Game.Instance.BoatUnboarded();
    }
}