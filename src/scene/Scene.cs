using System;
using System.Collections.Generic;
using System.Drawing;
using System.Xml.Linq;

namespace RayTracer
{
    /// <summary>
    /// Class to represent a ray traced scene, including the objects,
    /// light sources, and associated rendering logic.
    /// </summary>
    public class Scene
    {
        private SceneOptions options;
        private ISet<SceneEntity> entities;
        private ISet<PointLight> lights;
        private double _imagePlaneHeight;
        private double _imagePlaneWidth;
        private const double _fieldOfView = 60;
        private const double _degToRad = (Math.PI /180.0);

        /// <summary>
        /// Construct a new scene with provided options.
        /// </summary>
        /// <param name="options">Options data</param>
        public Scene(SceneOptions options = new SceneOptions())
        {
            this.options = options;
            this.entities = new HashSet<SceneEntity>();
            this.lights = new HashSet<PointLight>();            
        }

        /// <summary>
        /// Add an entity to the scene that should be rendered.
        /// </summary>
        /// <param name="entity">Entity object</param>
        public void AddEntity(SceneEntity entity)
        {
            this.entities.Add(entity);
        }

        /// <summary>
        /// Add a point light to the scene that should be computed.
        /// </summary>
        /// <param name="light">Light structure</param>
        public void AddPointLight(PointLight light)
        {
            this.lights.Add(light);
        }

        /// <summary>
        /// Render the scene to an output image. This is where the bulk
        /// of your ray tracing logic should go... though you may wish to
        /// break it down into multiple functions as it gets more complex!
        /// </summary>
        /// <param name="outputImage">Image to store render output</param>
        public void Render(Image outputImage)
        {
            ComputeWorldImageBounds(outputImage);
            Color Black = new Color(0, 0, 0);
            // Begin writing your code here...
            int depth = 0;
            int maxDepth = 10;
            
            for (var y = 0; y < outputImage.Height; y++)
            {
                for (var x = 0; x < outputImage.Width; x++)
                {
                    Color color = Black;
                    Color c = Black;
                    outputImage.SetPixel(x, y, Black);
                    for (var i=0; i<options.AAMultiplier; i++)
                    {
                        for(var j=0; j<options.AAMultiplier; j++)
                        {
                            var ray = PixelRay(x + ((double)i / options.AAMultiplier), y + ((double)j / options.AAMultiplier), 1.0/(2.0*options.AAMultiplier), outputImage);
                            c += recursiveRays(ray, depth, maxDepth);
                        }
                    }

                    color = c / (options.AAMultiplier * options.AAMultiplier);                                      
                    
                    outputImage.SetPixel(x, y, color);
                    
                   
                }
            }
            /*var ray1 = PixelRay(-1 + outputImage.Width/2.0, -1 + outputImage.Height/2.0, 1/ (2.0 * options.AAMultiplier), outputImage);
            Console.WriteLine((1/(2.0*options.AAMultiplier)).ToString());
            Console.WriteLine(ray1.Direction.ToString() + ", "+ ray1.Origin.ToString());
            outputImage.SetPixel(0, 0, new Color(1,1,1));*/
        }

        ///
        private Ray PixelRay(double x, double y, double offset, Image outputImage)
        {
            var normX = (x + offset) / outputImage.Width;
            var normY = (y + offset) / outputImage.Height;

            var worldPixelCoord = NormalizedImageToWorldCoord(normX, normY, outputImage);

            return new Ray(options.CameraPosition, worldPixelCoord);
        }

        private Vector3 NormalizedImageToWorldCoord(double x, double y, Image outputImage)
        {        
            var v = (new Vector3(
                this._imagePlaneWidth * (x - 0.5),
                this._imagePlaneHeight * (0.5 - y),
                1.0));
            var k = options.CameraAxis.Normalized();
            k = new Vector3(k.X, k.Y, k.Z);
            var theta =  options.CameraAngle * _degToRad;
            var vrot = v*Math.Cos(theta) + k.Cross(v)*Math.Sin(theta) + k*(k.Dot(v))*(1-Math.Cos(theta));            
            return (vrot).Normalized(); // Image plane is 1 unit from camera.
        }

        private void ComputeWorldImageBounds(Image outputImage)
        {
            var aspectRatio = (double)outputImage.Width / outputImage.Height;
            var fovLength = Math.Tan((_fieldOfView / 2.0) * _degToRad) * 2.0;

            // Note: We are using horizontal FOV here.
            this._imagePlaneWidth = fovLength;
            this._imagePlaneHeight = this._imagePlaneWidth / aspectRatio;            
        }

        private Color recursiveRays(Ray ray,  int depth, int maxDepth)
        {
            Color Black = new Color(0, 0, 0);
            Color color = Black;
            var offset = 0.00001;
            RayHit nearestHit = null;            

            foreach (var sceneEntity in this.entities)
            {                
                var hit = sceneEntity.Intersect(ray);                
                if (hit != null && ((hit?.Position - ray.Origin)?.Length() < (nearestHit?.Position - ray.Origin)?.Length() || nearestHit == null))
                {
                    if (depth > maxDepth)
                    {
                        color = sceneEntity.Material.Color;
                        nearestHit = hit;
                        continue;
                    }
                    color = Black;
                    if (sceneEntity.Material.Type == Material.MaterialType.Diffuse)
                    {
                        foreach (var lightSource in this.lights)
                        {
                            bool isShadow = false;

                            var shadowDir = (lightSource.Position - hit.Position).Normalized();
                            Ray shadowRay = new Ray(hit.Position + offset * (shadowDir), shadowDir);
                            Vector3 hitToLight = (lightSource.Position - hit.Position).Normalized();
                            Vector3 hitToRay = (ray.Origin - hit.Position).Normalized();
                            Vector3 surfaceNormal = hit.Normal.Normalized();
                            Vector3 negSurfaceNormal = -surfaceNormal;
                            Vector3 n = surfaceNormal;
                            if (surfaceNormal.Dot(hitToLight) >= 0)
                            {
                                //
                               // Console.WriteLine("here");
                                if (negSurfaceNormal.Dot(hitToRay)>=0)
                                {
                                    
                                    isShadow = true;
                                    nearestHit = hit;                                    
                                    continue;
                                }
                                
                            }else if(negSurfaceNormal.Dot(hitToLight) >= 0)
                            {
                                n = negSurfaceNormal;
                                //Console.WriteLine("here1");
                                if (surfaceNormal.Dot(hitToRay) >= 0)
                                {
                                    isShadow = true;
                                    nearestHit = hit;
                                    continue;
                                }
                            }



                            foreach (var sEntity in this.entities)
                            {
                                var shadowHit = sEntity.Intersect(shadowRay);

                                
                                if (shadowHit != null && (lightSource.Position - shadowHit.Position).Dot(lightSource.Position - hit.Position) > 0)
                                {
                                    isShadow = true;
                                    break;
                                }
                            }
                            if (isShadow)
                            {
                                //nearestHit = hit;
                                nearestHit = hit;
                                continue;
                            }

                            var L = lightSource.Position - hit.Position;
                            var Lhat = L.Normalized();
                            //Console.WriteLine(hit.Normal.ToString());
                            var k = n.Normalized().Dot(Lhat);
                            k = k <= 0 ? 0 : k;
                            color += sceneEntity.Material.Color * lightSource.Color * k;
                            nearestHit = hit;                         

                        }
                    }
                       
                    if (sceneEntity.Material.Type == Material.MaterialType.Reflective)
                    {
                        Ray R = hit.reflect(offset);
                        color += recursiveRays(R, depth + 1, maxDepth);
                    }
                    else if (sceneEntity.Material.Type == Material.MaterialType.Refractive)
                    {


                        //https://en.wikipedia.org/wiki/Fresnel_equations

                        Vector3 Nref = hit.Normal;
                        double Reff;
                        double ni = 1.0, nt = sceneEntity.Material.RefractiveIndex;
                        Color cReflect = Black, cRefract = Black;
                        double cosi =hit.Normal.Dot(hit.Incident);                        
                        if (cosi < 0)
                        {   
                            // we are outside of the surface
                            cosi = -cosi;
                            Ray R = hit.reflect(offset);
                            cReflect = recursiveRays(R, depth + 1, maxDepth);
                        }
                        else
                        {   // we are inside swap ni and nt
                            Ray R = hit.reflect(offset, true);
                            cReflect = recursiveRays(R, depth + 1, maxDepth);
                            Nref = -Nref;
                            nt = ni;
                            ni = sceneEntity.Material.RefractiveIndex;
                        }
                        double n = ni / nt;
                        double cosT2, cosT, sinT;
                        double sinT2 = n * n * (1 - cosi * cosi);// snells law
                        
                        if ( ((ni>nt)&& sinT2>1))
                        {
                            //total internal reflection
                           Reff = 1;
                            color += cReflect;
                        }
                        else
                        {
                            cosT2 = 1 - sinT2; // 1 - n^2 * sinI^2 = 1 - sinT^2 = cosT^2
                            cosT = Math.Sqrt(cosT2);
                            sinT = Math.Sqrt(sinT2); //snells law, T is transmited and I is Incident
                            double Rs = ((ni*cosi) - (nt*cosT))/((ni*cosi) + (nt*cosT));
                            double Rp = (-(ni * cosT)+ (nt * cosi)) / ((nt * cosi) + (ni * cosT));
                            Reff = (Rs * Rs + Rp * Rp) / 2.0;

                            if(Reff < 1)
                            {
                                var refDir = (cosT2 < 0) ? hit.Incident * 0 : (n * hit.Incident + (n * cosi - cosT) * Nref).Normalized();
                                var refPos = hit.Position + refDir * offset;
                                Ray refractionRay = new Ray(refPos, refDir);
                                cRefract = recursiveRays(refractionRay, depth + 1, maxDepth);
                                color += cReflect * Reff + cRefract * (1 - Reff);
                            }
                            
                        }   
                        
                    }
                    /* else
                     {
                         color = new Color(1,1,1);
                     }*/



                    nearestHit = hit;
                }
            }
            return color;

        }
    }
}
