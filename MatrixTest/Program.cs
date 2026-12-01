using _01_3D_Math;

var rotation = new Matrix3x3(
    0, -1, 0,
    1, 0, 0,
    0, 0, 1
);

//var result = rotation.Multiply(new Vector3D(3, 2, 1));
//Console.WriteLine(result);

//var restored = rotation.Transpose().Multiply(result);
//Console.WriteLine(restored);

//var identity = rotation.Transpose().Multiply(rotation);
//Console.WriteLine(identity);

//var twice = rotation.Multiply(rotation);
//Console.WriteLine(twice);

var rotation30 = Matrix3x3.RotationZ(30);
//Console.WriteLine(rotation30);
//var result30 = rotation30.Multiply(new Vector3D(1, 0, 0));
//Console.WriteLine(result30);

//var restored30 = rotation30.Transpose().Multiply(result30);

//double dx = restored30.X - 1.0;
//double dy = restored30.Y;
//double dz = restored30.Z;
//double error = Math.Sqrt(dx * dx + dy * dy + dz * dz);

//Console.WriteLine(restored30);
//Console.WriteLine($"복원 오차: {error:E}");
//Console.WriteLine($"허용오차 이내: {error <= 1e-10}");

//var rotation60 = Matrix3x3.RotationZ(60);
//var combined = rotation30.Multiply(rotation60);

//var combinedResult = combined.Multiply(new Vector3D(1, 0, 0));
//Console.WriteLine(combinedResult);

//var rotationX90 = Matrix3x3.RotationX(90);
//var resultX = rotationX90.Multiply(new Vector3D(0, 1, 0));
//Console.WriteLine(resultX);

var rx = Matrix3x3.RotationX(90);
var rz = Matrix3x3.RotationZ(90);
var v = new Vector3D(1, 0, 0);

// Z축 회전 후 X축 회전
var zThenX = rx.Multiply(rz).Multiply(v);

// X축 회전 후 Z축 회전
var xThenZ = rz.Multiply(rx).Multiply(v);

Console.WriteLine($"Z축 회전 후 X축 회전: {zThenX}");
Console.WriteLine($"X축 회전 후 Z축 회전: {xThenZ}");

var undo = Matrix3x3.RotationZ(-90)
    .Multiply(Matrix3x3.RotationX(-90));

var restored = undo.Multiply(zThenX);
Console.WriteLine($"복원 결과: {restored}");