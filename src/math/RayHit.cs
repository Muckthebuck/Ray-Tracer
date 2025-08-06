using System;

namespace RayTracer
{
    /// <summary>
    /// Class to represent ray hit data, including the position and
    /// normal of a hit (and optionally, other computed vectors).
    /// </summary>
    public class RayHit
    {
        private Vector3 position;
        private Vector3 normal;
        private Vector3 incident;        

        public RayHit(Vector3 position, Vector3 normal, Vector3 incident, Material material)
        {
            this.position = position;
            this.normal = normal;
            this.incident = incident;
        }

        // You may wish to write methods to compute other vectors, 
        // e.g. reflection, transmission, etc

        public Vector3 Position { get { return this.position; } }

        public Vector3 Normal { get { return this.normal; } }

        public Vector3 Incident { get { return this.incident; } }

        public Ray reflect(double offset, bool neg = false)
        {
            Vector3 iHat = incident.Normalized();
            Vector3 nHat = neg? -normal.Normalized(): normal.Normalized();
            Vector3 dir = (iHat - 2 * iHat.Dot(nHat) * nHat).Normalized();            
            Vector3 origin = position + offset * dir;
            return new Ray(origin, dir);
        }
    }
}
