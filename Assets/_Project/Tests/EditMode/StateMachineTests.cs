using System;
using FutharksAdventure.Core;
using NUnit.Framework;

namespace FutharksAdventure.Tests
{
    public class StateMachineTests
    {
        // --- Start ---

        [Test]
        public void Current_BeforeStart_IsNull()
        {
            var world = StateMachineWorld.Create();

            Assert.That(world.Machine.Current, Is.Null);
        }

        [Test]
        public void Start_CallsOnEnterOfInitialState()
        {
            var world = StateMachineWorld.Create();

            world.Machine.Start(world.A);

            Assert.That(world.Log, Is.EqualTo(new[] { "A.Enter" }));
        }

        [Test]
        public void Start_SetsCurrentToInitialState()
        {
            var world = StateMachineWorld.Create();

            world.Machine.Start(world.A);

            Assert.That(world.Machine.Current, Is.SameAs(world.A));
        }

        [Test]
        public void Start_CurrentIsAlreadySetDuringOnEnter()
        {
            var world = StateMachineWorld.Create();
            FakeState seen = null;
            world.A.OnEnterHook = () => seen = world.Machine.Current;

            world.Machine.Start(world.A);

            Assert.That(seen, Is.SameAs(world.A));
        }

        [Test]
        public void Start_CalledTwice_Throws()
        {
            var world = StateMachineWorld.Create();
            world.Machine.Start(world.A);

            Assert.Throws<InvalidOperationException>(() => world.Machine.Start(world.B));
        }

        [Test]
        public void Start_NullState_Throws()
        {
            var world = StateMachineWorld.Create();

            Assert.Throws<ArgumentNullException>(() => world.Machine.Start(null));
        }

        [Test]
        public void Fire_BeforeStart_Throws()
        {
            var world = StateMachineWorld.Create();
            world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B);

            Assert.Throws<InvalidOperationException>(() => world.Machine.Fire(TestTrigger.Go));
        }

        // --- Transition valide ---

        [Test]
        public void Fire_WithAction_OrderIsExitThenActionThenEnter()
        {
            var world = StateMachineWorld.Create();
            world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B).Execute(world.LoggedAction);
            world.StartInA();

            world.Machine.Fire(TestTrigger.Go);

            Assert.That(world.Log, Is.EqualTo(new[] { "A.Exit", StateMachineWorld.ACTION_LOG, "B.Enter" }));
        }

        [Test]
        public void Fire_WithoutAction_ExitThenEnter()
        {
            var world = StateMachineWorld.Create();
            world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B);
            world.StartInA();

            world.Machine.Fire(TestTrigger.Go);

            Assert.That(world.Log, Is.EqualTo(new[] { "A.Exit", "B.Enter" }));
        }

        [Test]
        public void Fire_ValidTransition_UpdatesCurrent()
        {
            var world = StateMachineWorld.Create();
            world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B);
            world.StartInA();

            world.Machine.Fire(TestTrigger.Go);

            Assert.That(world.Machine.Current, Is.SameAs(world.B));
        }

        [Test]
        public void Fire_CurrentDuringOnExit_IsSource()
        {
            var world = StateMachineWorld.Create();
            world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B);
            FakeState seen = null;
            world.A.OnExitHook = () => seen = world.Machine.Current;
            world.StartInA();

            world.Machine.Fire(TestTrigger.Go);

            Assert.That(seen, Is.SameAs(world.A));
        }

        [Test]
        public void Fire_CurrentDuringAction_IsSource()
        {
            var world = StateMachineWorld.Create();
            FakeState seen = null;
            world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B)
                .Execute(() => seen = world.Machine.Current);
            world.StartInA();

            world.Machine.Fire(TestTrigger.Go);

            Assert.That(seen, Is.SameAs(world.A));
        }

        [Test]
        public void Fire_CurrentDuringOnEnter_IsTarget()
        {
            var world = StateMachineWorld.Create();
            world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B);
            FakeState seen = null;
            world.B.OnEnterHook = () => seen = world.Machine.Current;
            world.StartInA();

            world.Machine.Fire(TestTrigger.Go);

            Assert.That(seen, Is.SameAs(world.B));
        }

        [Test]
        public void Fire_SameTriggerFromDifferentStates_FollowsArrowOfCurrentState()
        {
            // Go mène de A à B, puis de B à C : la flèche dépend de l'état courant
            var world = StateMachineWorld.Create();
            world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B);
            world.Machine.In(world.B).On(TestTrigger.Go).Goto(world.C);
            world.StartInA();

            world.Machine.Fire(TestTrigger.Go);
            world.Machine.Fire(TestTrigger.Go);

            Assert.That(world.Machine.Current, Is.SameAs(world.C));
            Assert.That(world.Log, Is.EqualTo(new[] { "A.Exit", "B.Enter", "B.Exit", "C.Enter" }));
        }

        [Test]
        public void Fire_RoundTrip_ReturnsToFirstStateAndReentersIt()
        {
            // Comme Menu -> Run -> Dead -> Menu : un état peut être réutilisé
            var world = StateMachineWorld.Create();
            world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B);
            world.Machine.In(world.B).On(TestTrigger.Back).Goto(world.A);
            world.StartInA();

            world.Machine.Fire(TestTrigger.Go);
            world.Machine.Fire(TestTrigger.Back);

            Assert.That(world.Machine.Current, Is.SameAs(world.A));
            Assert.That(world.Log, Is.EqualTo(new[] { "A.Exit", "B.Enter", "B.Exit", "A.Enter" }));
        }

        [Test]
        public void Fire_SelfTransition_ExitThenEnterSameState()
        {
            var world = StateMachineWorld.Create();
            world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.A);
            world.StartInA();

            world.Machine.Fire(TestTrigger.Go);

            Assert.That(world.Machine.Current, Is.SameAs(world.A));
            Assert.That(world.Log, Is.EqualTo(new[] { "A.Exit", "A.Enter" }));
        }

        // --- Transition inconnue ---

        [Test]
        public void Fire_UnknownTrigger_Throws()
        {
            var world = StateMachineWorld.Create();
            world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B);
            world.StartInA();

            Assert.Throws<InvalidOperationException>(() => world.Machine.Fire(TestTrigger.Other));
        }

        [Test]
        public void Fire_TriggerDeclaredOnlyForAnotherState_Throws()
        {
            // Back existe, mais seulement au départ de B
            var world = StateMachineWorld.Create();
            world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B);
            world.Machine.In(world.B).On(TestTrigger.Back).Goto(world.A);
            world.StartInA();

            Assert.Throws<InvalidOperationException>(() => world.Machine.Fire(TestTrigger.Back));
        }

        [Test]
        public void Fire_UnknownTrigger_NothingHappens()
        {
            var world = StateMachineWorld.Create();
            world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B);
            world.StartInA();

            Assert.Throws<InvalidOperationException>(() => world.Machine.Fire(TestTrigger.Other));

            Assert.That(world.Machine.Current, Is.SameAs(world.A));
            Assert.That(world.Log, Is.Empty);
        }

        // --- Fire pendant une transition (réentrance) ---
        // Chaque Fire interne vise une flèche qui EXISTE : seule la réentrance peut lever l'exception.

        [Test]
        public void Fire_DuringOnExit_Throws()
        {
            var world = StateMachineWorld.Create();
            world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B);
            world.Machine.In(world.A).On(TestTrigger.Other).Goto(world.C);
            world.A.OnExitHook = () => world.Machine.Fire(TestTrigger.Other);
            world.StartInA();

            Assert.Throws<InvalidOperationException>(() => world.Machine.Fire(TestTrigger.Go));
        }

        [Test]
        public void Fire_DuringAction_Throws()
        {
            var world = StateMachineWorld.Create();
            world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B)
                .Execute(() => world.Machine.Fire(TestTrigger.Other));
            world.Machine.In(world.A).On(TestTrigger.Other).Goto(world.C);
            world.StartInA();

            Assert.Throws<InvalidOperationException>(() => world.Machine.Fire(TestTrigger.Go));
        }

        [Test]
        public void Fire_DuringOnEnter_Throws()
        {
            var world = StateMachineWorld.Create();
            world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B);
            world.Machine.In(world.B).On(TestTrigger.Back).Goto(world.A);
            world.B.OnEnterHook = () => world.Machine.Fire(TestTrigger.Back);
            world.StartInA();

            Assert.Throws<InvalidOperationException>(() => world.Machine.Fire(TestTrigger.Go));
        }

        // --- Configuration ---

        [Test]
        public void Configure_DuplicateArrow_Throws()
        {
            var world = StateMachineWorld.Create();
            world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B);

            Assert.Throws<ArgumentException>(() => world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.C));
        }

        [Test]
        public void Configure_SameTriggerFromDifferentStates_IsAllowed()
        {
            var world = StateMachineWorld.Create();
            world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B);

            Assert.DoesNotThrow(() => world.Machine.In(world.B).On(TestTrigger.Go).Goto(world.C));
        }

        [Test]
        public void Configure_ExecuteTwiceOnSameArrow_Throws()
        {
            var world = StateMachineWorld.Create();
            var arrow = world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B);
            arrow.Execute(world.LoggedAction);

            Assert.Throws<InvalidOperationException>(() => arrow.Execute(world.LoggedAction));
        }

        [Test]
        public void Configure_InNull_Throws()
        {
            var world = StateMachineWorld.Create();

            Assert.Throws<ArgumentNullException>(() => world.Machine.In(null));
        }

        [Test]
        public void Configure_GotoNull_Throws()
        {
            var world = StateMachineWorld.Create();

            Assert.Throws<ArgumentNullException>(() => world.Machine.In(world.A).On(TestTrigger.Go).Goto(null));
        }

        [Test]
        public void Configure_ExecuteNull_Throws()
        {
            var world = StateMachineWorld.Create();
            var arrow = world.Machine.In(world.A).On(TestTrigger.Go).Goto(world.B);

            Assert.Throws<ArgumentNullException>(() => arrow.Execute(null));
        }
    }
}