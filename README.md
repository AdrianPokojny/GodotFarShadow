# GodotFarShadow
An experiment to display very far shadow in large scene in Godot

## Preview

[Demo Video](https://youtu.be/DnidyKy0Snc)

<img src="Documentation/Images/screenshot0.jpg" width=100% height=100% />

## Description

An experiment on Godot, using two subviewport displaying two scenes with two cameras.
One scene for distant objects, lights, and shadows, and one scene for closer objects.
Subviewport are used to display both cameras at the same time.

Issue :
You can see the limit between the two worlds when you move or rotate the camera. I am trying to create a smooth distance fade to solve the problem and blend both worlds nicely.