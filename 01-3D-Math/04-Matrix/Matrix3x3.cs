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
        /// 현재 행렬 M을 열벡터 v에 적용한 결과(M × v)를 반환합니다.
        /// </summary>
        /// <param name="v">현재 행렬로 변환할 3차원 열벡터입니다.</param>
        /// <returns>변환 결과를 담은 새로운 3차원 벡터입니다.</returns>
        /// <remarks>
        /// 각 결과 성분은 현재 행렬의 해당 행과 v의 내적으로 계산합니다.
        /// 현재 행렬이 회전행렬이면 벡터를 회전시키며, 원본 행렬과 입력 벡터는 변경하지 않습니다.
        /// </remarks>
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

        /// <summary>
        /// 현재 행렬 M과 오른쪽 행렬 other를 곱한 결과(M × other)를 반환합니다.
        /// </summary>
        /// <param name="other">현재 행렬의 오른쪽에 곱할 3×3 행렬입니다.</param>
        /// <returns>두 행렬의 곱을 담은 새로운 3×3 행렬입니다.</returns>
        /// <remarks>
        /// 결과의 (i, j) 성분은 현재 행렬의 i번째 행과 other의 j번째 열의 내적입니다.
        /// 열벡터에 적용할 때는 other의 변환이 먼저, 현재 행렬의 변환이 나중에 적용됩니다.
        /// 예: A.Multiply(B).Multiply(v)는 A.Multiply(B.Multiply(v))와 수학적으로 같습니다.
        /// 일반적으로 곱셈 순서를 바꾸면 결과가 달라집니다. 원본 두 행렬은 변경하지 않습니다.
        /// </remarks>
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

        /// <summary>
        /// 원점을 지나는 Z축을 기준으로 지정한 각도만큼 회전시키는 3×3 행렬을 생성합니다.
        /// </summary>
        /// <param name="angleDegree">도(degree) 단위의 회전각입니다. 양수는 오른손 규칙, 음수는 반대 방향입니다.</param>
        /// <returns>열벡터에 적용할 Z축 회전행렬입니다.</returns>
        /// <remarks>
        /// 입력 각도를 라디안으로 변환한 뒤 sin과 cos로 행렬 성분을 계산합니다.
        /// 회전 시 벡터의 Z 성분은 유지됩니다. +90°는 (1, 0, 0)을 약 (0, 1, 0)로 회전시킵니다.
        /// 각도만으로 새 행렬을 만드는 static 메서드이며, 벡터의 실제 회전 결과는 반환 행렬의 Multiply로 구합니다.
        /// 부동소수점 계산으로 작은 오차가 생길 수 있으므로 결과 비교에는 허용오차를 사용합니다.
        /// </remarks>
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

        /// <summary>
        /// 원점을 지나는 X축을 기준으로 지정한 각도만큼 회전시키는 3×3 행렬을 생성합니다.
        /// </summary>
        /// <param name="angleDegree">도(degree) 단위의 회전각입니다. 양수는 오른손 규칙, 음수는 반대 방향입니다.</param>
        /// <returns>열벡터에 적용할 X축 회전행렬입니다.</returns>
        /// <remarks>
        /// 입력 각도를 라디안으로 변환한 뒤 sin과 cos로 행렬 성분을 계산합니다.
        /// 회전 시 벡터의 X 성분은 유지됩니다. +90°는 (0, 1, 0)을 약 (0, 0, 1)로 회전시킵니다.
        /// 각도만으로 새 행렬을 만드는 static 메서드이며, 벡터의 실제 회전 결과는 반환 행렬의 Multiply로 구합니다.
        /// 부동소수점 계산으로 작은 오차가 생길 수 있으므로 결과 비교에는 허용오차를 사용합니다.
        /// </remarks>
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
