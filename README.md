# COMP30019 - Project 1 - Ray Tracer

**Name:** Mukul Chodhary \
**Student Number:** 1172562 \
**Username:** mchodhary \
**Email:** mchodhary@student.unimelb.edu.au

## Completed stages

Tick the stages bellow that you have completed so we know what to mark (by
editing README.md). **At most 9** marks can be chosen in total for stage
three. If you complete more than this many marks, pick your best one(s) to be
marked!

<!---
Tip: To tick, place an x between the square brackes [ ], like so: [x]
-->

##### Stage 1

- [x] Stage 1.1 - Familiarise yourself with the template
- [x] Stage 1.2 - Implement vector mathematics
- [x] Stage 1.3 - Fire a ray for each pixel
- [x] Stage 1.4 - Calculate ray-entity intersections
- [x] Stage 1.5 - Output primitives as solid colours

##### Stage 2

- [x] Stage 2.1 - Diffuse materials
- [x] Stage 2.2 - Shadow rays
- [x] Stage 2.3 - Reflective materials
- [x] Stage 2.4 - Refractive materials
- [x] Stage 2.5 - The Fresnel effect
- [x] Stage 2.6 - Anti-aliasing

##### Stage 3

- [ ] Option A - Emissive materials (+6)
- [ ] Option B - Ambient lighting/occlusion (+6)
- [x] Option C - OBJ models (+6)
- [ ] Option D - Glossy materials (+3)
- [x] Option E - Custom camera orientation (+3)
- [ ] Option F - Beer's law (+3)
- [ ] Option G - Depth of field (+3)

*Please summarise your approach(es) to stage 3 here.*

## Final scene render

Be sure to replace ```/images/final_scene.png``` with your final render so it
shows up here.

![My final render](images/final_scene.png)

This render took **38** minutes and **35** seconds on my laptop.

I used the following command to render the image exactly as shown:

```
dotnet run -- -f tests/final_scene.txt -o images/final_scene.png -x 4 --cam-pos -3,0,-2 --cam-angle 30 --cam-axis 0,1,0
```

## Implementation detials

Similar approach to Workshop 3 is taken when firing a ray for each pixel. World Imgae bounds are calculated in a similar way to Workshop3, but a horizontal FOV is used instead of vertical FOV. Pixel's coordinate is converted to World coordinate and a ray is fired from Camera to Pixel. \

Stage 2
1: Color of a diffuse surface is computed by iterating over all light sources and using the function provided in specifications, C = (N    L )CmCl. \
2: Hit position of pixel ray is used to fire another ray towards the light source. If the shadow ray hits an object, the contribution of the light source is ignored. To correctly render both sides of plane, it was figured out which side of plane a light hit the surface and which side the light source is. This distinction helped to render images with multiple light sources on either side of the plane. It was also found that a light might hit a surface parallel to its direction, or shadow ray might leave parallel to the surface plane. This introduces bugs, therefore this condition was resolved by adding an if statement. \
3: Light is reflected until it reaches a Diffuse type object or recursion depth reaches 10. \
4,5. Light is refracted based onn snell's law and Fresnel's effect is calculated similarly to the 'Reflections and Refraction in Ray Tracing [2]'. \
6. A 'sub-pixel' was also implemented to perform supersampling in Stage 2.6. Recursive Adaptive Sampling was considered as a possible optimisation for Anti-Aliasing but the effects for odd AAMultiplier were not as expected. Adaptive Sampling worked best with even AAMultiplier. \

Stage 3
###### C. OBJ models. 

An Obj file was read in and parsed line by line. All faces were stored as Triangle object and their vertex orders were switched to preserve Left Hand coordinate system of this ray tracer. \
A Spahere object was used as a hitbox to improve the time complexity as the ray intersection will be much faster than trying to figure out intersection with obj object's faces. This optimisation sped up the rendering time from 30 min to less than 3 min. However, time with -x 4 Aliasing still takes upto 40 min. 


###### E. Custom Camera Orientation. 


In extension 3E, a custom camera orientation extension was implemented. This utlilises Rodrigues' rotation formula to rotate the pixel ray. However, Rodrigues' rotation formula uses Right Hand Coordinate System. It was found that if, Z-coordinate of Camera rotation Axis is mulitplied by -1, it leads to rotation of the world space. So none of the values were needed to be negated to produce correct output.  \
In LH system, a positive z rotation is from +ve z axis to +ve axis. So camera is rotated on its local axis towards the right for +ve z rotations. Other two rotations, +ve x and +y follow the same convention. 


## Sample outputs

We have provided you with some sample tests located at ```/tests/*```. So you
have some point of comparison, here are the outputs our ray tracer solution
produces for given command line inputs (for the first two stages, left and right
respectively):

###### Sample 1

```
dotnet run -- -f tests/sample_scene_1.txt -o images/sample_scene_1.png -x 4
```

<p float="left">
  <img src="images/sample_scene_1_s1.png" />
  <img src="images/sample_scene_1_s2.png" /> 
</p>

###### Sample 2

```
dotnet run -- -f tests/sample_scene_2.txt -o images/sample_scene_2.png -x 4
```

<p float="left">
  <img src="images/sample_scene_2_s1.png" />
  <img src="images/sample_scene_2_s2.png" /> 
</p>


## References

*You must list any references you used - add them here!* \

[1] https://github.com/COMP30019/Workshop-3-Solution \
[2] https://graphics.stanford.edu/courses/cs148-10-summer/docs/2006--degreve--reflection_refraction.pdf \
[3] https://www.cs.utexas.edu/~theshark/courses/cs354/lectures/cs354-4.pdf \
[4] https://www.scratchapixel.com/lessons/3d-basic-rendering/introduction-to-ray-tracing/implementing-the-raytracing-algorithm \
[5] https://en.wikipedia.org/wiki/Wavefront_.obj_file#:~:text=The%20OBJ%20file%20format%20is,of%20vertices%2C%20and%20texture%20vertices. \
[5] https://en.wikipedia.org/wiki/Rodrigues'_rotation_formula 
