using RubyCube2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace RubyCube2Tests
{
    public class CubeRotationTests
    {
        [Theory]
        [InlineData(Move.F)]
        [InlineData(Move.R)]
        [InlineData(Move.U)]
        [InlineData(Move.B)]
        [InlineData(Move.L)]
        [InlineData(Move.D)]
        public void ClockwiseMove_FourTimes_ReturnsToInitialState(Move move)
        {
            Cube cube = Cube.CreateSolved();
            string initialState = CubeTestHelper.GetState(cube);

            cube.ApplyMove(move);
            cube.ApplyMove(move);
            cube.ApplyMove(move);
            cube.ApplyMove(move);

            string finalState = CubeTestHelper.GetState(cube);

            Assert.Equal(initialState, finalState);
        }

        [Theory]
        [InlineData(Move.FPrime)]
        [InlineData(Move.RPrime)]
        [InlineData(Move.UPrime)]
        [InlineData(Move.BPrime)]
        [InlineData(Move.LPrime)]
        [InlineData(Move.DPrime)]
        public void CounterClockwiseMove_FourTimes_ReturnsToInitialState(Move move)
        {
            Cube cube = Cube.CreateSolved();
            string initialState = CubeTestHelper.GetState(cube);

            cube.ApplyMove(move);
            cube.ApplyMove(move);
            cube.ApplyMove(move);
            cube.ApplyMove(move);

            string finalState = CubeTestHelper.GetState(cube);

            Assert.Equal(initialState, finalState);
        }

        [Theory]
        [InlineData(Move.F, Move.FPrime)]
        [InlineData(Move.R, Move.RPrime)]
        [InlineData(Move.U, Move.UPrime)]
        [InlineData(Move.B, Move.BPrime)]
        [InlineData(Move.L, Move.LPrime)]
        [InlineData(Move.D, Move.DPrime)]
        public void MoveThenInverseMove_ReturnsToInitialState(Move move, Move inverseMove)
        {
            Cube cube = Cube.CreateSolved();
            string initialState = CubeTestHelper.GetState(cube);

            cube.ApplyMove(move);
            cube.ApplyMove(inverseMove);

            string finalState = CubeTestHelper.GetState(cube);

            Assert.Equal(initialState, finalState);
        }

        [Fact]
        public void RequiredTtcMoveSequence_ChangesCubeState()
        {
            Cube cube = Cube.CreateSolved();
            string initialState = CubeTestHelper.GetState(cube);

            CubeTestHelper.ApplyMoves(
                cube,
                Move.F,
                Move.RPrime,
                Move.U,
                Move.BPrime,
                Move.L,
                Move.DPrime
            );

            string finalState = CubeTestHelper.GetState(cube);

            Assert.NotEqual(initialState, finalState);
        }

        [Fact]
        public void CombinedMoves_WithReverseSequence_ReturnsToInitialState()
        {
            Cube cube = Cube.CreateSolved();
            string initialState = CubeTestHelper.GetState(cube);

            CubeTestHelper.ApplyMoves(
                cube,
                Move.F,
                Move.B,
                Move.R,
                Move.UPrime,
                Move.L,
                Move.DPrime,

                Move.D,
                Move.LPrime,
                Move.U,
                Move.RPrime,
                Move.BPrime,
                Move.FPrime
            );

            string finalState = CubeTestHelper.GetState(cube);

            Assert.Equal(initialState, finalState);
        }
    }
}
