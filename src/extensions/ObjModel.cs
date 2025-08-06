using System;
using System.IO;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace RayTracer
{
    /// <summary>
    /// Add-on option C. You should implement your solution in this class template.
    /// </summary>
    public class ObjModel : SceneEntity
    {
        private Material material;
        private List<Vector3> vertices;
        private List<Vector3> normals;
        private List<Triangle> triangles;
        private Sphere sphere;

        /// <summary>
        /// Construct a new OBJ model.
        /// </summary>
        /// <param name="objFilePath">File path of .obj</param>
        /// <param name="offset">Vector each vertex should be offset by</param>
        /// <param name="scale">Uniform scale applied to each vertex</param>
        /// <param name="material">Material applied to the model</param>
        public ObjModel(string objFilePath, Vector3 offset, double scale, Material material)
        {
            this.material = material;
            this.vertices = new List<Vector3>();
            this.normals = new List<Vector3>();
            this.triangles = new List<Triangle>();

            Regex rV3 = new Regex(@"(-?\d+.\d+)");
            Regex rF = new Regex(@"(\d+)\/\/(\d+)");
            Vector3 hitSpherePosition;
            double hitSphereRadius;
            Vector3 max = new Vector3(double.MinValue, double.MinValue, double.MinValue);
            Vector3 min = new Vector3(double.MaxValue, double.MaxValue, double.MaxValue);

            // Here's some code to get you started reading the file...
            string[] lines = File.ReadAllLines(objFilePath);
            for (int i = 0; i < lines.Length; i++)
            {
                // The current line is lines[i]
                if (lines[i][0] == '#') { continue; }
                else if (lines[i][0] == 'v' && lines[i][1] == ' ')
                {
                    List<double> val = new List<double>(3);
                    foreach (Match m in rV3.Matches(lines[i]))
                    {
                        _ = double.TryParse(m.Value, out double v);
                        val.Add(v * scale);
                    }
                    Vector3 temp = offset + new Vector3(val[0], val[1], -val[2]);

                    max = this.giveMax(temp, max);
                    min = this.giveMin(temp, min);
                    vertices.Add(temp);
                }
                else if (lines[i][0] == 'v' && lines[i][1] == 'n')
                {
                    List<double> val = new List<double>(3);
                    foreach (Match m in rV3.Matches(lines[i]))
                    {
                        _ = double.TryParse(m.Value, out double v);
                        val.Add(v);
                    }
                    normals.Add(new Vector3(val[0], val[1], -val[2]).Normalized());

                }
                else if (lines[i][0] == 'f')
                {
                    List<int> v = new List<int>(3);
                    List<int> n = new List<int>(3);
                    foreach (Match m in rF.Matches(lines[i]))
                    {
                        _ = Int32.TryParse(m.Groups[1].ToString(), out int o1);

                        _ = Int32.TryParse(m.Groups[2].ToString(), out int o2);
                        //Console.Write(o1.ToString() + "//" + o2.ToString()+ " ");
                        v.Add(o1 - 1);
                        n.Add(o2 - 1);

                    }

                    triangles.Add(new Triangle(vertices[v[0]], vertices[v[2]], vertices[v[1]],normals[n[0]], normals[n[2]], normals[n[1]], material));
                }

            }
            hitSphereRadius = (max - min).Length()/2;
            hitSpherePosition = (max + min) / 2.0;
            this.sphere = new Sphere(hitSpherePosition, hitSphereRadius, material);

        }
        /// <summary>
        /// Given a ray, determine whether the ray hits the object
        /// and if so, return relevant hit data (otherwise null).
        /// </summary>
        /// <param name="ray">Ray data</param>
        /// <returns>Ray hit data, or null if no hit</returns>
        public RayHit Intersect(Ray ray)
        {
            if (this.sphere.Intersect(ray) == null)
            {
                return null;
            }


            RayHit nearestHit = null;
            foreach (var t in triangles)
            {
                var hit = t.Intersect(ray);
                if (hit != null && ((hit?.Position - ray.Origin)?.Length() < (nearestHit?.Position - ray.Origin)?.Length() || nearestHit == null))
                {

                    nearestHit = hit;
                }
            }
            return nearestHit;
        }

        /// <summary>
        /// The material attached to this object.
        /// </summary>
        public Material Material { get { return this.material; } }

        private Vector3 giveMax(Vector3 temp, Vector3 max)
        {
            double x = max.X, y = max.Y, z = max.Z;
            if (temp.X > max.X)
            {
                 x = temp.X;
            }
            if (temp.Y > max.Y)
            {
                y = temp.Y;
            }
            if (temp.Z > max.Z)
            {
                z = temp.Z;
            }
            return new Vector3(x,y,z);
        }

        private Vector3 giveMin(Vector3 temp, Vector3 min)
        {
            double x = min.X, y = min.Y, z = min.Z;
            if (min.X > temp.X)
            {
                x = temp.X;
            }
            if (min.Y > temp.Y)
            {
                y = temp.Y;
            }
            if (min.Z > temp.Z)
            {
                z = temp.Z;
            }
            return new Vector3(x,y,z);
        }
    }

    

}
