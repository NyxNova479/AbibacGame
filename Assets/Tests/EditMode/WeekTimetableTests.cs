using System;
using System.Collections.Generic;
using AbibacGame.Simulation;
using NUnit.Framework;

namespace AbibacGame.Tests.EditMode
{
    /// <summary>
    /// Tests de l'EXERCICE 10a. Semaine de 4 créneaux : prof 0, prof 1, prof 2, prof 0.
    /// Les actions sont de simples string : la classe est générique.
    /// </summary>
    [Category("Exercice10")]
    public class WeekTimetableTests
    {
        private static WeekTimetable<string> CreateWeek() => new WeekTimetable<string>(new List<int> { 0, 1, 2, 0 });

        [Test]
        public void NewWeek_HasEmptySlots_WithTheirTeacher()
        {
            var week = CreateWeek();

            Assert.That(week.SlotCount, Is.EqualTo(4));
            Assert.That(week.TeacherOf(1), Is.EqualTo(1));
            Assert.That(week.TeacherOf(3), Is.EqualTo(0));
            for (int slot = 0; slot < week.SlotCount; slot++)
            {
                Assert.That(week.ActionAt(slot), Is.Null);
            }
        }

        [Test]
        public void Assign_ThenReplace()
        {
            var week = CreateWeek();

            week.Assign(2, "Débat");
            Assert.That(week.ActionAt(2), Is.EqualTo("Débat"));

            week.Assign(2, "Analyse d'article");
            Assert.That(week.ActionAt(2), Is.EqualTo("Analyse d'article"));
        }

        [Test]
        public void Clear_AndClearAll()
        {
            var week = CreateWeek();
            week.Assign(0, "Cours");
            week.Assign(1, "Lecture");

            week.Clear(0);
            Assert.That(week.ActionAt(0), Is.Null);
            Assert.That(week.ActionAt(1), Is.EqualTo("Lecture"));

            week.ClearAll();
            Assert.That(week.ActionAt(1), Is.Null);
        }

        [Test]
        public void ChangingSourceList_DoesNotChangeTimetable()
        {
            var teachers = new List<int> { 0, 1 };
            var week = new WeekTimetable<string>(teachers);

            teachers[0] = 2;

            Assert.That(week.TeacherOf(0), Is.EqualTo(0));
        }

        [Test]
        public void InvalidArguments_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => new WeekTimetable<string>(null));
            Assert.Throws<ArgumentException>(() => new WeekTimetable<string>(new List<int>()));
            Assert.Throws<ArgumentException>(() => new WeekTimetable<string>(new List<int> { 0, -1 }));

            var week = CreateWeek();
            Assert.Throws<ArgumentOutOfRangeException>(() => week.TeacherOf(4));
            Assert.Throws<ArgumentOutOfRangeException>(() => week.ActionAt(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => week.Assign(4, "Cours"));
            Assert.Throws<ArgumentOutOfRangeException>(() => week.Clear(4));
            Assert.Throws<ArgumentNullException>(() => week.Assign(0, null));
        }
    }
}
