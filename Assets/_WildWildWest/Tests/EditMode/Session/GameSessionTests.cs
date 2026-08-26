using NUnit.Framework;
using WildWildWest.Core.Session;

namespace WildWildWest.Tests.EditMode.Session
{
    [TestFixture]
    public sealed class GameSessionTests
    {
        private sealed class RecordingState : IGameState
        {
            public int EnterCount { get; private set; }

            public void Enter() => EnterCount++;

            public void Exit()
            {
            }
        }

        private GameStateMachine machine;
        private RecordingState gameplay;
        private RecordingState victory;
        private RecordingState defeat;
        private GameSession session;

        [SetUp]
        public void SetUp()
        {
            machine = new GameStateMachine();
            gameplay = new RecordingState();
            victory = new RecordingState();
            defeat = new RecordingState();
            session = new GameSession(machine, gameplay, victory, defeat);
        }

        [Test]
        public void Begin_EntersGameplay()
        {
            session.Begin();

            Assert.That(session.IsPlaying, Is.True);
            Assert.That(gameplay.EnterCount, Is.EqualTo(1));
        }

        [Test]
        public void NotifyPlayerDied_EntersDefeat()
        {
            session.Begin();

            session.NotifyPlayerDied();

            Assert.That(session.Current, Is.SameAs(defeat));
            Assert.That(defeat.EnterCount, Is.EqualTo(1));
        }

        [Test]
        public void NotifyWavesCleared_EntersVictory()
        {
            session.Begin();

            session.NotifyWavesCleared();

            Assert.That(session.Current, Is.SameAs(victory));
            Assert.That(victory.EnterCount, Is.EqualTo(1));
        }

        [Test]
        public void NotifyPlayerDied_AfterVictory_IsIgnored()
        {
            session.Begin();
            session.NotifyWavesCleared();

            session.NotifyPlayerDied();

            Assert.That(session.Current, Is.SameAs(victory));
            Assert.That(defeat.EnterCount, Is.Zero);
        }

        [Test]
        public void NotifyWavesCleared_AfterDefeat_IsIgnored()
        {
            session.Begin();
            session.NotifyPlayerDied();

            session.NotifyWavesCleared();

            Assert.That(session.Current, Is.SameAs(defeat));
            Assert.That(victory.EnterCount, Is.Zero);
        }

        [Test]
        public void NotifyPlayerDied_CalledTwice_EntersDefeatOnce()
        {
            session.Begin();

            session.NotifyPlayerDied();
            session.NotifyPlayerDied();

            Assert.That(defeat.EnterCount, Is.EqualTo(1));
        }

        [Test]
        public void NotifyWavesCleared_BeforeBegin_IsIgnored()
        {
            session.NotifyWavesCleared();

            Assert.That(victory.EnterCount, Is.Zero);
        }
    }
}
