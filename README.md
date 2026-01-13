# GodotFarShadow
An experiment to display very far shadow in large scene in Godot.

## Preview

[Demo Video](https://youtu.be/DnidyKy0Snc)

<img src="Documentation/Images/screenshot0.jpg" width=100% height=100% />

## Description

The goal is to render shadows much further than what max shadow distance is able to, while keeping shadows near player sharp.
It works with two scenes, one displaying distant objects (including mesh, shadows and lights) and one for nearby objects.
I used subviewports to display the cameras of both worlds, which are synchronized using a script that moves them accordingly.
The world displaying bigger objects is scaled down, 1m in the player scene = 0.01m in larger skybox scene.

Inspired by Source engine's skybox. 

Improvements :
The scene for larger object "FarWorld" could contain only big object and "NearWorld" could contain both small and large object or even just the small ones.

Issue :
You can see the limit between the two worlds when you move or rotate the camera. I am trying to create a smooth distance fade to solve the problem and blend both worlds nicely.
