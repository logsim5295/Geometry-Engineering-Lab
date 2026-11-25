using _01_3D_Math;

var rotation = new Matrix3x3(
    0, -1, 0,
    1, 0, 0,
    0, 0, 1
);

var result = rotation.Multiply(new Vector3D(3, 2, 1));
Console.WriteLine(result);

var restored = rotation.Transpose().Multiply(result);
Console.WriteLine(restored);