using UnityEngine;

namespace Crest2D
{
    public sealed class TruckMotor : MonoBehaviour
    {
        public float topSpeed = 15, reverseSpeed = 6, acceleration = 10, braking = 24;
        public float airTurn = 150, airAcceleration = 440;
        public Rigidbody2D Body { get; private set; }
        public bool Grounded { get; private set; }
        readonly ContactPoint2D[] contacts = new ContactPoint2D[32];
        [SerializeField] CircleCollider2D rear, front;
        [SerializeField] BoxCollider2D roof;
        float invertedTime, reverseHold;

        public Vector2 massCenter = new Vector2(0, -.25f);
        internal void Bind()
        {
            Body = GetComponent<Rigidbody2D>();
            Body.centerOfMass = massCenter;
        }

        internal void Build()
        {
            Body = gameObject.AddComponent<Rigidbody2D>();
            Body.mass = 10;
            Body.gravityScale = 1.5f;
            Body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var frame = gameObject.AddComponent<BoxCollider2D>();
            frame.size = new Vector2(3.6f, .65f);
            roof = gameObject.AddComponent<BoxCollider2D>();
            roof.size = new Vector2(1.8f, .65f);
            roof.offset = new Vector2(-.2f, .64f);
            rear = Wheel(-1.22f);
            front = Wheel(1.22f);
            Body.centerOfMass = new Vector2(0, -.25f);
        }

        CircleCollider2D Wheel(float x)
        {
            var wheel = gameObject.AddComponent<CircleCollider2D>();
            wheel.offset = new Vector2(x, -.55f);
            wheel.radius = .6f;
            return wheel;
        }

        internal void Place(Vector2 point)
        {
            Body.position = point;
            Body.rotation = 0;
            Body.linearVelocity = Vector2.zero;
            Body.angularVelocity = 0;
            Body.WakeUp();
            invertedTime = reverseHold = 0;
            Grounded = false;
        }

        Vector2 Surface(Collider2D part)
        {
            Vector2 sum = Vector2.zero;
            int count = part.GetContacts(contacts);
            for (int i = 0; i < count; i++)
                {
                Vector2 n = contacts[i].normal;
                Vector2 towardPart = (Vector2)part.bounds.center - contacts[i].point;
                if (Vector2.Dot(n,towardPart) < 0) n = -n;
                if (n.y > .48f && towardPart.y > 0) sum += n;
            }
            return sum.normalized;
        }

        // Returns true after two seconds stranded on the roof.
        internal bool Step(float gas, float brake, float pitch, float dt)
        {
            if (gas > .1f || brake > .1f) Body.WakeUp();
            Vector2 normal = (Surface(rear) + Surface(front)).normalized;
            Grounded = normal.y > 0;
            Vector2 v = Body.linearVelocity;
            bool inverted = Mathf.Cos(Body.rotation * Mathf.Deg2Rad) < -.5f;
            bool stuck = inverted && Surface(roof).y > 0 && v.sqrMagnitude < .25f
                         && Mathf.Abs(Body.angularVelocity) < 10;
            invertedTime = stuck ? invertedTime + dt : 0;
            if (Grounded)
            {
                // Change only the tangent component. Keep collision and landing velocity.
                Vector2 tangent = new Vector2(normal.y, -normal.x);
                float speed = Vector2.Dot(v, tangent);
                float next = speed;
                // Forward always points toward increasing world X.
                reverseHold = brake > .1f && gas <= .1f && speed <= .15f
                    ? reverseHold + dt : 0;
                if (gas > .1f)
                {
                    next = Mathf.MoveTowards(Mathf.Max(0,speed), Mathf.Abs(topSpeed),
                        Mathf.Abs(acceleration) * gas * dt);
                }
                else if (brake > .1f)
                {
                    next = reverseHold >= .35f
                        ? Mathf.MoveTowards(speed, -Mathf.Abs(reverseSpeed), acceleration * brake * dt)
                        : Mathf.MoveTowards(speed, 0, braking * brake * dt);
                }
                if (next != speed) Body.linearVelocity = v + tangent * (next - speed);
            }
            else if (!inverted || Surface(roof).y == 0)
            {
                Body.angularVelocity = Mathf.MoveTowards(Body.angularVelocity,
                    -pitch * airTurn, airAcceleration * dt);
            }
            return invertedTime >= 2;
        }
    }
}



