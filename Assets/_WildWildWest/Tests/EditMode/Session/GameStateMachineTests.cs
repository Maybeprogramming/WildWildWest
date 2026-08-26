using NUnit.Framework;
using WildWildWest.Core.Session;

namespace WildWildWest.Tests.EditMode.Session
{
    [TestFixture]
    public sealed class GameStateMachineTests
    {
        private sealed class RecordingState : IGameState
        {
            public int EnterCount { get; private set; }

            public int ExitCount { get; private set; }

            public void Enter() => EnterCount++;

            public void Exit() => ExitCount++;
        }

        [Test]
        public void Start_EntersTheInitialState()
        {
            var machine = new GameStateMachine();
            var initial = new RecordingState();

            machine.Start(initial);

            Assert.That(initial.EnterCount, Is.EqualTo(1));
        }

        [Test]
        public void Start_CalledTwice_Throws()
        {
            var machine = new GameStateMachine();
            machine.Start(new RecordingState());

            Assert.That(() => machine.Start(new RecordingState()), Throws.InvalidOperationException);
        }

        [Test]
        public void TransitionTo_ExitsTheOldStateAndEntersTheNewOne()
        {
            var machine = new GameStateMachine();
            var from = new RecordingState();
            var to = new RecordingState();
            machine.Start(from);

            machine.TransitionTo(to);

            Assert.That(from.ExitCount, Is.EqualTo(1));
            Assert.That(to.EnterCount, Is.EqualTo(1));
        }

        [Test]
        public void TransitionTo_SameInstance_DoesNothing()
        {
            var machine = new GameStateMachine();
            var state = new RecordingState();
            machine.Start(state);

            machine.TransitionTo(state);

            Assert.That(state.EnterCount, Is.EqualTo(1));
            Assert.That(state.ExitCount, Is.Zero);
        }

        [Test]
        public void TransitionTo_Null_Throws()
        {
            var machine = new GameStateMachine();
            machine.Start(new RecordingState());

            Assert.That(() => machine.TransitionTo(null), Throws.ArgumentNullException);
        }
    }
}
