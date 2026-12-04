using NUnit.Framework;
using RPGFramework.Audio.Music;
using RPGFramework.Battle.SharedTypes;
using RPGFramework.Battle.SharedTypes.Constants;
using RPGFramework.Battle.SharedTypes.Stores;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;
using RPGFramework.Menu.SharedTypes.Constants;

namespace RPGFramework.ModuleRouter.Tests
{
    /// <summary>An item's effect starts a battle from the menu, opened over the place the player is in.</summary>
    internal sealed class WhenTheMenuStartsABattle
    {
        private TestRouting   m_Routing;
        private IModuleRouter m_Router;
        private ModuleChange  m_Change;

        [SetUp]
        public void SetUp()
        {
            m_Routing = new TestRouting();
            m_Router  = m_Routing.Router();
            m_Change  = m_Router.Route(MenuConstants.MODULE_ID, MenuOutcomes.START_BATTLE);
        }

        [TearDown]
        public void TearDown()
        {
            m_Routing.Destroy();
        }

        [Test]
        public void ThenTheBattleTakesThePlaceOfTheMenuAndWhatIsUnderIt()
        {
            Assert.AreEqual(ModuleChangeKind.Clear, m_Change.Kind);
            Assert.AreEqual(BattleConstants.MODULE_ID, m_Change.ModuleId);
        }

        [Test]
        public void ThenTheMusicIsHandedOverAsAFieldsIs()
        {
            Assert.AreEqual($"pause, play {TestRouting.BATTLE_MUSIC}", m_Routing.Music.Log);
            Assert.IsTrue(((IPausedMusicStore)m_Routing.PausedMusic).TryTake(out MusicSnapshot _));
        }

        [Test]
        public void ThenTheBattleGoesBackToThePlace()
        {
            ((IBattleCompleteStateStore)m_Routing.BattleCompleteState).Set(BattleCompleteState.VICTORY);

            ModuleChange back = m_Router.Route(BattleConstants.MODULE_ID, BattleOutcomes.FINISHED);

            Assert.AreEqual(ModuleChangeKind.Replace, back.Kind);
            Assert.AreEqual(TestRouting.CURRENT_MODULE, back.ModuleId);
            Assert.AreEqual(ModuleEntries.RETURN, back.Entry);
        }
    }
}
