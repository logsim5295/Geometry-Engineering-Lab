using System;
using System.Collections.Generic;
using System.Text;

namespace _01_3D_Math
{
    public readonly record struct Matrix3x3(
        double M11, double M12, double M13,
        double M21, double M22, double M23,
        double M31, double M32, double M33)
    {
        #region Property
        #endregion

        #region private
        #endregion

        #region public
        /// <summary>
        /// 현재 행렬과 열벡터 v를 곱한 결과(M × v)를 반환합니다.
        /// 각 결과 성분은 행렬의 해당 행과 v의 내적으로 계산합니다.
        /// 원본 행렬과 입력 벡터는 변경하지 않습니다.
        /// </summary>
        /// <param name="v">변환할 3차원 벡터입니다.</param>
        /// <returns>행렬을 적용한 새로운 3차원 벡터입니다.</returns>
        public Vector3D Multiply(Vector3D v)
        {
            return new Vector3D(
                M11 * v.X + M12 * v.Y + M13 * v.Z,
                M21 * v.X + M22 * v.Y + M23 * v.Z,
                M31 * v.X + M32 * v.Y + M33 * v.Z
                );
        }

        /// <summary>
        /// 현재 행렬의 행과 열을 맞바꾼 전치행렬을 반환합니다.
        /// 원본의 (i, j) 성분은 결과의 (j, i) 성분이 됩니다.
        /// 원본 행렬은 변경하지 않습니다.
        /// </summary>
        /// <returns>행과 열이 교환된 새로운 3×3 행렬입니다.</returns>
        /// <remarks>
        /// 회전행렬처럼 정규직교인 행렬에서는 전치행렬이 역행렬과 같습니다.
        /// 일반 행렬에서는 전치행렬과 역행렬이 같다고 보장할 수 없습니다.
        /// </remarks>
        public Matrix3x3 Transpose()
        {
            return new Matrix3x3(
                M11, M21, M31,
                M12, M22, M32,
                M13, M23, M33
                );
        }

        public Matrix3x3 Multiply(Matrix3x3 other)
        {
            return new Matrix3x3(
                M11 * other.M11 + M12 * other.M21 + M13 * other.M31,
                M11 * other.M12 + M12 * other.M22 + M13 * other.M32,
                M11 * other.M13 + M12 * other.M23 + M13 * other.M33,

                M21 * other.M11 + M22 * other.M21 + M23 * other.M31,
                M21 * other.M12 + M22 * other.M22 + M23 * other.M32,
                M21 * other.M13 + M22 * other.M23 + M23 * other.M33,

                M31 * other.M11 + M32 * other.M21 + M33 * other.M31,
                M31 * other.M12 + M32 * other.M22 + M33 * other.M32,
                M31 * other.M13 + M32 * other.M23 + M33 * other.M33
                );
        }

        public static Matrix3x3 RotationZ(double angleDegree)
        {
            var radian = angleDegree * Math.PI / 180;
            var cos = Math.Cos(radian);
            var sin = Math.Sin(radian);
            return new Matrix3x3(
                cos, -sin, 0,
                sin, cos, 0,
                0, 0, 1
                );
        }

        public static Matrix3x3 RotationX(double angleDegree)
        {
            var radian = angleDegree * Math.PI / 180;
            var cos = Math.Cos(radian);
            var sin = Math.Sin(radian);
            return new Matrix3x3(
                1, 0, 0,
                0, cos, -sin,
                0, sin, cos
                );
        }
        #endregion
    }
}
