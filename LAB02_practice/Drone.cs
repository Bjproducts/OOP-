using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GDIDrawer;
using System.Numerics;
using System.Drawing;
namespace LAB02_practice
{
    internal class Drone :IComparable<Drone>
    {
        public static float Drag { get; set; } = 0.995f;

        private static Random rand = new Random();

        private static readonly Color _color = Color.Gray;

        private Vector2 _position;

        private Vector2 _velocity;

        private Vector2 _target; 
        
        public Vector2 Position => _position;

        public Vector2 Velocity => _velocity;

        public Vector2 Target
        {
            get { 
            
                return _target; 
            } private set {
                _target = value;
            }
        }

        public int Radius { get; private set; }
        
        public float Energy { get; private set; }

        public int Collisions { get; private set; }

        public int TotalCollisons { get; private set; }

        public Color DroneColor { get; private set; }

        public bool Active
        {
            get
            {
                return Energy > 0;
            }
        }

        public Drone(CDrawer canvas , Color color)
        {
            DroneColor = color;

           Radius = rand.Next(15, 36);

            _position = new Vector2(rand.Next(Radius , canvas.ScaledWidth - Radius) , rand.Next(Radius,canvas.ScaledHeight - Radius));

            _target = new Vector2(rand.Next(Radius, canvas.ScaledWidth - Radius), rand.Next(Radius, canvas.ScaledHeight - Radius));

            _velocity = Vector2.Zero;

            Energy = rand.Next(70, 101);

        }

        public Drone(CDrawer canvas)
        {
            Radius = 20;

            DroneColor = Color.Cyan;

            Energy = 120;

            _position = new Vector2(rand.Next(Radius, canvas.ScaledWidth - Radius), rand.Next(Radius, canvas.ScaledHeight - Radius));

            _target = new Vector2(rand.Next(Radius, canvas.ScaledWidth - Radius), rand.Next(Radius, canvas.ScaledHeight - Radius));

            _velocity = Vector2.Zero;
        }

        public void SetTarget(Vector2 target)
        {
            Target = target;
        }

        public void SetVelocity(Vector2 velocity)
        {
            _velocity = velocity;
        }

        public void ResetCollisions()
        {
            Collisions = 0;
        }

        public void Recharge(float amount)
        {
            if (amount <= 0)
                return;
            Energy += amount;

            if (Energy > 120)
                Energy = 120;
        }

        public override bool Equals(object obj)
        {
            if (!(obj is Drone other))
                return false;

            int comibnedRadius = Radius + other.Radius;

            float distancesBetweenCenters = Vector2.DistanceSquared(Position, other.Position);

            return distancesBetweenCenters <= comibnedRadius * comibnedRadius;
        }

        public override int GetHashCode()
        {
            return 1;
        }

        public override string ToString()
        {
            return $"{Radius} : {Energy} : {Collisions}";    
        }

        public void Show(CDrawer canvas)
        {
            int diameter = Radius * 2;
            if (Active)
            {
                canvas.AddCenteredEllipse((int)_position.X, (int)_position.Y, diameter, diameter, DroneColor, 2, Color.Black);

                canvas.AddLine((int)_position.X, (int)_position.Y, (int)_target.X, (int)_target.Y, Color.Green);

                canvas.AddText(ToString() , 8, (int)_position.X - Radius , (int)_position.Y - Radius, diameter , diameter , Color.Black);
            }
            else
            {
                canvas.AddCenteredEllipse((int)_position.X, (int)_position.Y, diameter, diameter, _color, 3, Color.Red);

                canvas.AddLine((int)_position.X, (int)_position.Y, (int)_target.X, (int)_target.Y, Color.Red);
                canvas.AddText(ToString(), 8, (int)_position.X, (int)_position.Y, diameter, diameter, Color.Black);
            }

        }

        public void Move(CDrawer canvas , List<Drone> drones)
        {
            if (!Active)
            {
                _velocity = Vector2.Zero;
                return;
            }

            Vector2 direction = Target - _position;
            
            
            if(direction != Vector2.Zero)
            {
                direction = Vector2.Normalize(direction);

                Vector2 acceleration = direction * 0.4f;

                _velocity += acceleration;
            }

            if(_velocity.Length() > 8f)
            {
                _velocity = Vector2.Normalize(_velocity) * 8f;
            }

            _velocity *= Drag;

            float energyLoss = _velocity.Length() * 0.02f;

            Energy -= energyLoss;

            if (Energy < 0)
                Energy = 0;

            float distanceToTargetSqaured = Vector2.DistanceSquared(_position, Target);


            if(distanceToTargetSqaured <= Radius * Radius)
            {
                Target = new Vector2(rand.Next(Radius , canvas.ScaledWidth - Radius) , rand.Next(Radius , canvas.ScaledHeight-Radius));
            }


            float nextX = _position.X +_velocity.X;
            float nextY = _position.Y +_velocity.Y;

            if (nextX - Radius <= 0 ||
    nextX + Radius >= canvas.ScaledWidth)
            {
                _velocity.X *= -1;
            }

            if (nextY - Radius <= 0 ||
                nextY + Radius >= canvas.ScaledHeight)
            {
                _velocity.Y *= -1;
            }

            _position += _velocity;

            foreach (Drone targetDrone in drones)
            {
                if (ReferenceEquals(this, targetDrone))
                    continue;

                if (Equals(targetDrone))
                {
                    ProcessCollision(targetDrone);
                }
            }

        }

        private void ProcessCollision(Drone other)
        {
            Vector2 distance = other._position - _position;
            if (distance == Vector2.Zero)
                return;

            float distanceBetweenCenters = distance.Length();
            Vector2 normal = distance / distanceBetweenCenters;
            float combinedRadius = Radius + other.Radius;

            // Move the other drone far enough to clear the overlap.
            float overlap = combinedRadius - distanceBetweenCenters;
            if (overlap > 0)
                other._position += normal * overlap;

            // Drones that are already moving apart do not bounce again.
            if (Vector2.Dot(other._velocity - _velocity, normal) > 0)
                return;

            // Use each radius as its share of the center-of-mass velocity.
            Vector2 centerVelocity = _velocity * (Radius / combinedRadius)
                + other._velocity * (other.Radius / combinedRadius);

            _velocity = Vector2.Reflect(_velocity - centerVelocity, normal) + centerVelocity;
            other._velocity = Vector2.Reflect(other._velocity - centerVelocity, -normal)
                + centerVelocity;

            Collisions++;
            TotalCollisons++;

            other.Collisions++;
            other.TotalCollisons++;

            Energy -= 2f;
            other.Energy -= 2f;

            if (Energy < 0)
                Energy = 0;

            if (other.Energy < 0)
                other.Energy = 0;
        }
        public int CompareTo(Drone obj)
        {
            if (obj == null)
                return -1;
            return obj.Radius.CompareTo(Radius);// i think its wronf
        }

        public static int CompareEnergy(Drone left , Drone right)
        {
            if (ReferenceEquals(left, right))
                return 0;

            if (left == null)
                return 1;

            if (right == null)
                return -1;

            return right.Energy.CompareTo(left.Energy);
        }

        public static int CompareCollisons(Drone left, Drone right)
        {
            if (ReferenceEquals(left, right))
                return 0;

            if (left == null)
                return 1;

            if (right == null)
                return -1;

            return right.Collisions.CompareTo(left.Collisions);
        }

        public static int CompareTotalCollisons(Drone left, Drone right)
        {
            if (ReferenceEquals(left, right))
                return 0;

            if (left == null)
                return 1;

            if (right == null)
                return -1;

            return right.TotalCollisons.CompareTo(left.TotalCollisons);
        }

        public static bool isDisabled(Drone drone)
        {
            if (drone.Energy <= 0)
                return true;
            else
                return false;

        }




    }
}

