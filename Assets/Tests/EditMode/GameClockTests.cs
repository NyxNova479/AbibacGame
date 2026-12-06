using System;
using System.Collections.Generic;
using AbibacGame.Core;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>
    /// Tests de l'EXERCICE 3a. On utilise un petit calendrier (2 semaines × 3 trimestres) :
    /// une année = 6 avances, le cycle complet = 18 avances.
    /// </summary>
    [Category("Exercice3")]
    public class GameClockTests
    {
        private const int WeeksPerTerm = 2;
        private const int TermsPerYear = 3;
        private const int AdvancesPerYear = WeeksPerTerm * TermsPerYear;
        private const int AdvancesPerCycle = AdvancesPerYear * 3;

        private static GameClock CreateClock() => new GameClock(WeeksPerTerm, TermsPerYear);

        private static void Advance(GameClock clock, int times)
        {
            for (int i = 0; i < times; i++)
            {
                clock.AdvanceWeek();
            }
        }

        [Test]
        public void NewClock_StartsAtSecondeTerm1Week1()
        {
            var clock = CreateClock();

            Assert.That(clock.Year, Is.EqualTo(SchoolYear.Seconde));
            Assert.That(clock.Term, Is.EqualTo(1));
            Assert.That(clock.Week, Is.EqualTo(1));
            Assert.That(clock.IsCycleOver, Is.False);
        }

        [Test]
        public void Constructor_InvalidSettings_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new GameClock(0, 3));
            Assert.Throws<ArgumentOutOfRangeException>(() => new GameClock(12, 0));
        }

        [Test]
        public void AdvanceWeek_InsideTerm_IncrementsWeekAndRaisesWeekAdvanced()
        {
            var clock = CreateClock();
            int receivedWeek = 0;
            clock.WeekAdvanced += week => receivedWeek = week;

            clock.AdvanceWeek();

            Assert.That(clock.Week, Is.EqualTo(2));
            Assert.That(receivedWeek, Is.EqualTo(2));
        }

        [Test]
        public void AdvanceWeek_AtEndOfTerm_StartsNextTermAndRaisesTermEndedOnce()
        {
            var clock = CreateClock();
            var endedTerms = new List<int>();
            clock.TermEnded += term => endedTerms.Add(term);

            Advance(clock, WeeksPerTerm);

            Assert.That(clock.Term, Is.EqualTo(2));
            Assert.That(clock.Week, Is.EqualTo(1));
            Assert.That(endedTerms, Is.EqualTo(new[] { 1 }));
        }

        [Test]
        public void AdvanceWeek_AtEndOfYear_StartsPremiereAndRaisesYearEnded()
        {
            var clock = CreateClock();
            var endedYears = new List<SchoolYear>();
            clock.YearEnded += year => endedYears.Add(year);

            Advance(clock, AdvancesPerYear);

            Assert.That(clock.Year, Is.EqualTo(SchoolYear.Premiere));
            Assert.That(clock.Term, Is.EqualTo(1));
            Assert.That(clock.Week, Is.EqualTo(1));
            Assert.That(endedYears, Is.EqualTo(new[] { SchoolYear.Seconde }));
        }

        [Test]
        public void AdvanceWeek_AtEndOfTerm_RaisesEventsInOrder_WithStateAlreadyUpdated()
        {
            var clock = CreateClock();
            var log = new List<string>();
            clock.TermEnded += term => log.Add($"TermEnded {term}");
            clock.WeekAdvanced += week => log.Add($"WeekAdvanced {week}, trimestre {clock.Term}");

            Advance(clock, WeeksPerTerm);

            // La semaine 2 du trimestre 1, puis la fin du trimestre 1, puis la semaine 1 du trimestre 2.
            Assert.That(log, Is.EqualTo(new[]
            {
                "WeekAdvanced 2, trimestre 1",
                "TermEnded 1",
                "WeekAdvanced 1, trimestre 2",
            }));
        }

        [Test]
        public void AdvanceWeek_AtEndOfTerminale_EndsCycleWithoutNewWeek()
        {
            var clock = CreateClock();
            var log = new List<string>();
            Advance(clock, AdvancesPerCycle - 1);
            clock.WeekAdvanced += week => log.Add("WeekAdvanced");
            clock.TermEnded += term => log.Add($"TermEnded {term}");
            clock.YearEnded += year => log.Add($"YearEnded {year}");
            clock.CycleEnded += () => log.Add("CycleEnded");

            clock.AdvanceWeek();

            Assert.That(clock.IsCycleOver, Is.True);
            Assert.That(log, Is.EqualTo(new[] { "TermEnded 3", "YearEnded Terminale", "CycleEnded" }));
        }

        [Test]
        public void AdvanceWeek_AfterCycleEnded_Throws()
        {
            var clock = CreateClock();
            Advance(clock, AdvancesPerCycle);

            Assert.Throws<InvalidOperationException>(() => clock.AdvanceWeek());
        }
    }
}
