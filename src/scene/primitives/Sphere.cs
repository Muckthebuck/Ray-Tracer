using System;

namespace RayTracer
{
    /// <summary>
    /// Class to represent an (infinite) plane in a scene.
    /// </summary>
    public class Sphere : SceneEntity
    {
        private Vector3 center;
        private double radius;
        private Material material;

        /// <summary>
        /// Construct a sphere given its center point and a radius.
        /// </summary>
        /// <param name="center">Center of the sphere</param>
        /// <param name="radius">Radius of the spher</param>
        /// <param name="material">Material assigned to the sphere</param>
        public Sphere(Vector3 center, double radius, Material material)
        {
            this.center = center;
            this.radius = radius;
            this.material = material;
        }

        /// <summary>
        /// Determine if a ray intersects with the sphere, and if so, return hit data.
        /// reference from https://www.codeproject.com/Articles/19732/Simple-Ray-Tracing-in-C 
        /// </summary>
        /// <param name="ray">Ray to check</param>
        /// <returns>Hit data (or null if no intersection)</returns>
        public RayHit Intersect(Ray ray)
        {
            // Write your code here...
            double A = ray.Direction.LengthSq();
            double B = 2.0 * (ray.Origin.Dot(ray.Direction) - (ray.Direction.Dot(this.center)));
            double C = (ray.Origin - this.center).LengthSq() - radius * radius;
            double D = B * B - 4 * A * C;
            double t1, t2;
            double t = -1.0;
            if (D >= 0)
            {
                t1 = (-B - Math.Sqrt(D)) / (2.0 * A);
                t2 = (-B + Math.Sqrt(D)) / (2.0 * A);
                t = -1.0;
                if (t1 >= 0 && t2 >= 0)
                {
                    t = Math.Min(t1, t2);
                }
                else if (t1 < 0 && t2 >= 0)
                {
                    t = t2;
                }
                else if (t1 >= 0 && t2 < 0)
                {
                    t = t1;
                }

                if (t >= Double.Epsilon)
                {
                    var hitPosition = ray.Origin + ray.Direction * t;
                    var normal = hitPosition - this.center;
                    return new RayHit(hitPosition, normal.Normalized(), ray.Direction.Normalized(), this.material);
                }
            }

                /*Refeercne
                 * https://www.scratchapixel.com/code.php?id=3&origin=/lessons/3d-basic-rendering/introduction-to-ray-tracing
                 *//*
             Vector3 l = center - ray.Origin;
            double tca = l.Dot(ray.Direction.Normalized());
            if (tca < 0) return null;
            double d2 = l.Dot(l) - tca * tca;
            if (d2 > (radius * radius)) return null;
            double thc = Math.Sqrt(radius * radius - d2);
            t1 = tca - thc;
            t2 = tca + thc;
            t = -1.0;
            if (t1 >= 0 && t2 >= 0)
            {
                t = Math.Min(t1, t2);
            }
            else if (t1 < 0 && t2 >= 0)
            {
                t = t2;
            }
            else if (t1 >= 0 && t2 < 0)
            {
                t = t1;
            }
            else
            {
                return null;
            }

            if (t >= Double.Epsilon)
            {
                var hitPosition = ray.Origin + ray.Direction * t;
                var normal = hitPosition - this.center;
                return new RayHit(hitPosition, normal.Normalized(), ray.Direction.Normalized(), this.material);
            }
*/



            return null;
        }

        /// <summary>
        /// The material of the sphere.
        /// </summary>
        public Material Material { get { return this.material; } }
    }

}
