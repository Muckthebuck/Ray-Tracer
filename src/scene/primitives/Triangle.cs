using System;

namespace RayTracer
{
    /// <summary>
    /// Class to represent a triangle in a scene represented by three vertices.
    /// </summary>
    public class Triangle : SceneEntity
    {
        private Vector3 v0, v1, v2, n0, n1, n2;
        private bool vn = false;
        private Material material;

        /// <summary>
        /// Construct a triangle object given three vertices.
        /// </summary>
        /// <param name="v0">First vertex position</param>
        /// <param name="v1">Second vertex position</param>
        /// <param name="v2">Third vertex position</param>
        /// <param name="material">Material assigned to the triangle</param>
        public Triangle(Vector3 v0, Vector3 v1, Vector3 v2, Material material)
        {
            this.v0 = v0;
            this.v1 = v1;
            this.v2 = v2;
            this.material = material;
        }

        public Triangle(Vector3 v0, Vector3 v1, Vector3 v2, Vector3 n0, Vector3 n1, Vector3 n2, Material material)
        {
            this.v0 = v0;
            this.v1 = v1;
            this.v2 = v2;
            this.n0 = n0;
            this.n1 = n1;
            this.n2 = n2;
            this.vn = true;
            this.material = material;
        }

        /// <summary>
        /// Determine if a ray intersects with the triangle, and if so, return hit data.
        /// </summary>
        /// <param name="ray">Ray to check</param>
        /// <returns>Hit data (or null if no intersection)</returns>
        public RayHit Intersect(Ray ray)
        {
            // Write your code here...
            var A = v0;
            var B = v1;
            var C = v2;
            Vector3 E1 = B - A;
            Vector3 E2 = C - A;
            var N = E1.Cross(E2);
            double det = -ray.Direction.Dot(N);
            double invdet = 1.0 / det;
            Vector3 A0 = ray.Origin - A;
            Vector3 DAO = A0.Cross(ray.Direction);
            double u = E2.Dot(DAO) * invdet;
            double v = -E1.Dot(DAO) * invdet;
            var t = A0.Dot(N) * invdet;
            if (det >= double.Epsilon && t >= 0.0 && u >= 0.0 && v >= 0.0 && (u + v) <= 1.0)
            {
                var hitPosition = ray.Origin + ray.Direction * t;
                var faceNormal = N.Normalized();
                if (this.vn)
                {
                    var Area = N.Length() / 2;
                    var alpha = ((B - hitPosition).Cross(C - hitPosition).Length() / 2) / Area;
                    var beta = ((A - hitPosition).Cross(C - hitPosition).Length() / 2) / Area;
                    var gamma = ((B - hitPosition).Cross(A - hitPosition).Length() / 2) / Area;
                    faceNormal = (alpha * n0 + beta * n1 + gamma * n2).Normalized();
                }
                
                return new RayHit(hitPosition, faceNormal, ray.Direction.Normalized(), this.material);
            }

            var center = (v0 + v1 + v2) / 3;
            var n = v0.Cross(v1) + v1.Cross(v2) + v2.Cross(v0);
            n = N.Normalized();
            var denom = n.Dot(ray.Direction);


            if (Math.Abs(denom) > double.Epsilon)
            {
                t = n.Dot(center - ray.Origin) / denom;
                if (t > float.Epsilon)
                {
                    var hitPosition = ray.Origin + ray.Direction * t;

                    if((B-A).Cross(hitPosition-A).Dot(n)>=0 && (C - B).Cross(hitPosition - B).Dot(n) >= 0 && (A - C).Cross(hitPosition - C).Dot(n) >= 0)
                    {                        
                        var faceNormal = N.Normalized();
                        if (this.vn)
                        {
                            var Area = N.Length() / 2;
                            var alpha = ((B - hitPosition).Cross(C - hitPosition).Length() / 2) / Area;
                            var beta = ((A - hitPosition).Cross(C - hitPosition).Length() / 2) / Area;
                            var gamma = ((B - hitPosition).Cross(A - hitPosition).Length() / 2) / Area;
                            faceNormal = (alpha * n0 + beta * n1 + gamma * n2).Normalized();
                        }
                        return new RayHit(hitPosition, faceNormal, ray.Direction, this.material);
                    }
                    /*var aPP0P1 = TriangleArea(hitPosition, v0, v1);
                    var aPP1P2 = TriangleArea(hitPosition, v1, v2);
                    var aPP2P0 = TriangleArea(hitPosition, v2, v0);
                    var aTotal = aPP0P1 + aPP1P2 + aPP2P0;
                    var aTriangle = TriangleArea(v0, v1, v2);

                    if ((aTotal - aTriangle) <= double.Epsilon)
                    {
                        return new RayHit(hitPosition, n, ray.Direction, this.material);
                    }*/
                }
            }
            return null;
        }


        /// <summary>
        /// The material of the triangle.
        /// </summary>
        public Material Material { get { return this.material; } }

        private double TriangleArea(Vector3 P0, Vector3 P1, Vector3 P2)
        {
            var p0 = P1 - P0;
            var p1 = P2 - P0;
            var cp = p0.Cross(p1);
            return cp.Length() / 2;
        }
    }

}
