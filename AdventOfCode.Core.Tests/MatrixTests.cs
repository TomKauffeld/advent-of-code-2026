namespace AdventOfCode.Core.Tests
{
    public class MatrixTests
    {

        [Test]
        public void TestGaussianElimination()
        {
            // Example from
            // https://en.wikipedia.org/wiki/System_of_linear_equations#Row_reduction
            Matrix matrix = new(4, 3);
            matrix.SetValue(0, 0, 1);
            matrix.SetValue(1, 0, 3);
            matrix.SetValue(2, 0, -2);
            matrix.SetValue(3, 0, 5);
            matrix.SetValue(0, 1, 3);
            matrix.SetValue(1, 1, 5);
            matrix.SetValue(2, 1, 6);
            matrix.SetValue(3, 1, 7);
            matrix.SetValue(0, 2, 2);
            matrix.SetValue(1, 2, 4);
            matrix.SetValue(2, 2, 3);
            matrix.SetValue(3, 2, 8);

            Matrix result = matrix.GaussianElimination();
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.GetValue(0, 0), Is.EqualTo(1d).Within(Matrix.Tolerance));
                Assert.That(result.GetValue(1, 0), Is.Zero.Within(Matrix.Tolerance));
                Assert.That(result.GetValue(2, 0), Is.Zero.Within(Matrix.Tolerance));
                Assert.That(result.GetValue(3, 0), Is.EqualTo(-15d).Within(Matrix.Tolerance));
                Assert.That(result.GetValue(0, 1), Is.Zero.Within(Matrix.Tolerance));
                Assert.That(result.GetValue(1, 1), Is.EqualTo(1d).Within(Matrix.Tolerance));
                Assert.That(result.GetValue(2, 1), Is.Zero.Within(Matrix.Tolerance));
                Assert.That(result.GetValue(3, 1), Is.EqualTo(8d).Within(Matrix.Tolerance));
                Assert.That(result.GetValue(0, 2), Is.Zero.Within(Matrix.Tolerance));
                Assert.That(result.GetValue(1, 2), Is.Zero.Within(Matrix.Tolerance));
                Assert.That(result.GetValue(2, 2), Is.EqualTo(1d).Within(Matrix.Tolerance));
                Assert.That(result.GetValue(3, 2), Is.EqualTo(2d).Within(Matrix.Tolerance));
            }
        }
    }
}
