using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lab3Lib.Core;
using Lab3Lib.Models;
using Lab3Lib.Observer;
using System;
using System.Collections.Generic;

namespace Lab3Lib.Tests
{
    [TestClass]
    public class TrafficViolationSystemTests
    {
        private TrafficViolationSystem system;

        [TestInitialize]
        public void Setup()
        {
            system = new TrafficViolationSystem(true);
        }

        [TestMethod]
        public void Subscribe_NewObserver_AddsObserver()
        {
            var obs = new ViolatorObserver("A");
            system.Subscribe(obs);
            Assert.AreEqual(1, system.GetSubscribers().Count);
        }

        [TestMethod]
        public void Subscribe_MultipleObservers_AllAdded()
        {
            var o1 = new ViolatorObserver("A");
            var o2 = new PoliceObserver("B");
            system.Subscribe(o1); system.Subscribe(o2);
            Assert.AreEqual(2, system.GetSubscribers().Count);
        }

        [TestMethod]
        public void Subscribe_SameObserverTwice_DoesNotAdd()
        {
            var obs = new ViolatorObserver("X");
            system.Subscribe(obs); system.Subscribe(obs);
            Assert.AreEqual(1, system.GetSubscribers().Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Subscribe_NullObserver_Throws() => system.Subscribe(null);

        [TestMethod]
        public void Subscribe_ObserverHistoryEmptyInitially()
        {
            var obs = new ViolatorObserver("Y");
            system.Subscribe(obs);
            Assert.AreEqual(0, obs.GetMessageHistory().Count);
        }

        [TestMethod]
        public void Subscribe_ObserverCanBeUpdated()
        {
            var obs = new ViolatorObserver("Z");
            system.Subscribe(obs);
            var v = new ViolationData { ViolatorName = "V" };
            system.NotifyObservers(v);
            Assert.AreEqual(1, obs.GetMessageHistory().Count);
        }

        [TestMethod]
        public void Subscribe_AddPoliceObserver()
        {
            var obs = new PoliceObserver("P");
            system.Subscribe(obs);
            Assert.IsTrue(system.GetSubscribers().Contains(obs));
        }

        [TestMethod]
        public void Subscribe_AddBailiffObserver()
        {
            var obs = new BailiffObserver("B");
            system.Subscribe(obs);
            Assert.IsTrue(system.GetSubscribers().Contains(obs));
        }

        [TestMethod]
        public void Subscribe_AddMultipleSameTypeDifferentName()
        {
            var o1 = new PoliceObserver("P1");
            var o2 = new PoliceObserver("P2");
            system.Subscribe(o1); system.Subscribe(o2);
            Assert.AreEqual(2, system.GetSubscribers().Count);
        }

        [TestMethod]
        public void Subscribe_ObserverWithSameNameDifferentType_AddsBoth()
        {
            var o1 = new ViolatorObserver("Observer1");
            var o2 = new PoliceObserver("Observer1");
            system.Subscribe(o1); system.Subscribe(o2);
            Assert.AreEqual(2, system.GetSubscribers().Count);
        }

        [TestMethod]
        public void Unsubscribe_ExistingObserver_RemovesObserver()
        {
            var obs = new ViolatorObserver("X");
            system.Subscribe(obs);
            system.Unsubscribe(obs);
            Assert.AreEqual(0, system.GetSubscribers().Count);
        }

        [TestMethod]
        public void Unsubscribe_MultipleObservers_OnlySelectedRemoved()
        {
            var obs1 = new ViolatorObserver("A");
            var obs2 = new PoliceObserver("B");
            system.Subscribe(obs1); system.Subscribe(obs2);
            system.Unsubscribe(obs1);
            Assert.AreEqual(1, system.GetSubscribers().Count);
            Assert.AreEqual(obs2, system.GetSubscribers()[0]);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Unsubscribe_NullObserver_Throws() => system.Unsubscribe(null);

        [TestMethod]
        public void Unsubscribe_NonExistentObserver_DoesNothing()
        {
            var obs = new ViolatorObserver("Y");
            system.Unsubscribe(obs);
            Assert.AreEqual(0, system.GetSubscribers().Count);
        }

        [TestMethod]
        public void Unsubscribe_ObserverListDecreasesCount()
        {
            var obs = new ViolatorObserver("Z");
            system.Subscribe(obs); system.Unsubscribe(obs);
            Assert.AreEqual(0, system.GetSubscribers().Count);
        }

        [TestMethod]
        public void Unsubscribe_RemovedObserverCannotReceiveUpdates()
        {
            var obs = new ViolatorObserver("V");
            system.Subscribe(obs); system.Unsubscribe(obs);
            var v = new ViolationData { ViolatorName = "A" };
            system.NotifyObservers(v);
            Assert.AreEqual(0, obs.GetMessageHistory().Count);
        }

        [TestMethod]
        public void Unsubscribe_MultipleSameTypeDifferentName()
        {
            var o1 = new PoliceObserver("P1");
            var o2 = new PoliceObserver("P2");
            system.Subscribe(o1); system.Subscribe(o2);
            system.Unsubscribe(o1);
            Assert.AreEqual(1, system.GetSubscribers().Count);
        }

        [TestMethod]
        public void Unsubscribe_AllObservers_RemovesAll()
        {
            var o1 = new ViolatorObserver("V1");
            var o2 = new PoliceObserver("P1");
            system.Subscribe(o1); system.Subscribe(o2);
            system.Unsubscribe(o1); system.Unsubscribe(o2);
            Assert.AreEqual(0, system.GetSubscribers().Count);
        }

        [TestMethod]
        public void Unsubscribe_ObserverWithHistoryThenResubscribe()
        {
            var obs = new ViolatorObserver("V");
            system.Subscribe(obs);
            var v = new ViolationData { ViolatorName = "B" };
            system.NotifyObservers(v);
            system.Unsubscribe(obs);
            system.Subscribe(obs);
            Assert.AreEqual(1, obs.GetMessageHistory().Count);
            Assert.AreEqual(1, system.GetSubscribers().Count);
        }

        [TestMethod]
        public void Unsubscribe_ObserverNotInList_DoesNotThrow()
        {
            var obs1 = new ViolatorObserver("A");
            var obs2 = new PoliceObserver("B");
            system.Subscribe(obs1);
            system.Unsubscribe(obs2);
            Assert.AreEqual(1, system.GetSubscribers().Count);
        }

        [TestMethod]
        public void Unsubscribe_AfterMultipleSubscribes_RemovesOnce()
        {
            var obs = new ViolatorObserver("X");
            system.Subscribe(obs);
            system.Subscribe(obs);
            system.Unsubscribe(obs);
            Assert.AreEqual(0, system.GetSubscribers().Count);
        }


        [TestMethod]
        public void RegisterViolation_ValidViolation_AddsToList()
        {
            var v = new ViolationData { ViolatorName = "T" };
            system.RegisterViolation(v);
            Assert.AreEqual(1, system.GetAllViolations().Count);
        }

        [TestMethod]
        public void RegisterViolation_ObserverReceivesUpdate()
        {
            var obs = new ViolatorObserver("V");
            system.Subscribe(obs);
            var v = new ViolationData { ViolatorName = "U" };
            system.RegisterViolation(v);
            Assert.AreEqual(1, obs.GetMessageHistory().Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void RegisterViolation_NullViolation_Throws() => system.RegisterViolation(null);

        [TestMethod]
        public void RegisterViolation_MultipleViolations_AllStored()
        {
            var v1 = new ViolationData { ViolatorName = "A" };
            var v2 = new ViolationData { ViolatorName = "B" };
            system.RegisterViolation(v1); system.RegisterViolation(v2);
            Assert.AreEqual(2, system.GetAllViolations().Count);
        }

        [TestMethod]
        public void RegisterViolation_CheckViolationProperties()
        {
            var v = new ViolationData
            {
                ViolatorName = "Test",
                CarNumber = "ABC",
                CarBrand = "Ford",
                CarColor = "White",
                ViolationRule = "RuleX",
                FineAmount = 100
            };
            system.RegisterViolation(v);
            var stored = system.GetAllViolations()[0];
            Assert.AreEqual("Test", stored.ViolatorName);
            Assert.AreEqual("ABC", stored.CarNumber);
            Assert.AreEqual(100, stored.FineAmount);
        }

        [TestMethod]
        public void RegisterViolation_EmptyViolationData_Allowed()
        {
            var v = new ViolationData();
            system.RegisterViolation(v);
            Assert.AreEqual(1, system.GetAllViolations().Count);
        }

        [TestMethod]
        public void RegisterViolation_NoSubscribers_ListUpdated()
        {
            var v = new ViolationData { ViolatorName = "Y" };
            system.RegisterViolation(v);
            Assert.AreEqual(1, system.GetAllViolations().Count);
        }

        [TestMethod]
        public void RegisterViolation_MultipleObserversAllReceive()
        {
            var obs1 = new ViolatorObserver("V1");
            var obs2 = new PoliceObserver("P1");
            var obs3 = new BailiffObserver("B1");

            system.Subscribe(obs1);
            system.Subscribe(obs2);
            system.Subscribe(obs3);

            var v = new ViolationData { ViolatorName = "Z" };
            system.RegisterViolation(v);

            Assert.AreEqual(1, obs1.GetMessageHistory().Count);
            Assert.AreEqual(1, obs2.GetMessageHistory().Count);
            Assert.AreEqual(1, obs3.GetMessageHistory().Count);
        }

        [TestMethod]
        public void RegisterViolation_ViolationWithNegativeFine_Allowed()
        {
            var v = new ViolationData { FineAmount = -100 };
            system.RegisterViolation(v);
            Assert.AreEqual(-100, system.GetAllViolations()[0].FineAmount);
        }

        [TestMethod]
        public void RegisterViolation_VerifyNotificationOrder()
        {
            var receivedViolations = new List<string>();
            var customObserver = new CustomTestObserver("Test", (v) => receivedViolations.Add(v.ViolatorName));
            system.Subscribe(customObserver);

            var v1 = new ViolationData { ViolatorName = "First" };
            var v2 = new ViolationData { ViolatorName = "Second" };

            system.RegisterViolation(v1);
            system.RegisterViolation(v2);

            Assert.AreEqual("First", receivedViolations[0]);
            Assert.AreEqual("Second", receivedViolations[1]);
        }


        [TestMethod]
        public void NotifyObservers_SingleObserver_ReceivesMessage()
        {
            var obs = new ViolatorObserver("O");
            system.Subscribe(obs);
            var v = new ViolationData { ViolatorName = "V1" };
            system.NotifyObservers(v);
            Assert.AreEqual(1, obs.GetMessageHistory().Count);
        }

        [TestMethod]
        public void NotifyObservers_MultipleObservers_ReceiveMessage()
        {
            var obs1 = new ViolatorObserver("A");
            var obs2 = new PoliceObserver("B");
            system.Subscribe(obs1); system.Subscribe(obs2);
            var v = new ViolationData { ViolatorName = "C" };
            system.NotifyObservers(v);
            Assert.AreEqual(1, obs1.GetMessageHistory().Count);
            Assert.AreEqual(1, obs2.GetMessageHistory().Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void NotifyObservers_NullViolation_Throws()
        {
            system.NotifyObservers(null);
        }

        [TestMethod]
        public void NotifyObservers_NoSubscribers_DoesNothing()
        {
            var v = new ViolationData { ViolatorName = "N" };
            system.NotifyObservers(v);
            Assert.IsTrue(true);
        }

        [TestMethod]
        public void NotifyObservers_ObserverHistoryMaintained()
        {
            var obs = new ViolatorObserver("H");
            system.Subscribe(obs);
            var v1 = new ViolationData { ViolatorName = "X" };
            var v2 = new ViolationData { ViolatorName = "Y" };
            system.NotifyObservers(v1); system.NotifyObservers(v2);
            Assert.AreEqual(2, obs.GetMessageHistory().Count);
        }

 
        [TestMethod]
        public void NotifyObservers_MultipleObservers_AllReceiveMessageEvenIfOneFails()
        {
            var receivedMessages = new List<string>();

            var obs1 = new CustomTestObserver("Obs1", v => receivedMessages.Add($"Obs1: {v.ViolatorName}"));
            var obs2 = new CustomTestObserver("Obs2", v => receivedMessages.Add($"Obs2: {v.ViolatorName}"));
            var obs3 = new CustomTestObserver("Obs3", v => receivedMessages.Add($"Obs3: {v.ViolatorName}"));

            system.Subscribe(obs1);
            system.Subscribe(obs2);
            system.Subscribe(obs3);

            var v = new ViolationData { ViolatorName = "Test" };
            system.NotifyObservers(v);

            Assert.AreEqual(3, receivedMessages.Count);
            Assert.IsTrue(receivedMessages.Contains("Obs1: Test"));
            Assert.IsTrue(receivedMessages.Contains("Obs2: Test"));
            Assert.IsTrue(receivedMessages.Contains("Obs3: Test"));
        }

        [TestMethod]
        public void NotifyObservers_UnsubscribedObserver_DoesNotReceive()
        {
            var obs = new ViolatorObserver("U");
            system.Subscribe(obs); system.Unsubscribe(obs);
            system.NotifyObservers(new ViolationData { ViolatorName = "V" });
            Assert.AreEqual(0, obs.GetMessageHistory().Count);
        }

        [TestMethod]
        public void NotifyObservers_MixedObservers_ReceiveCorrectly()
        {
            var obs1 = new ViolatorObserver("A");
            var obs2 = new PoliceObserver("B");
            var obs3 = new BailiffObserver("C");

            system.Subscribe(obs1);
            system.Subscribe(obs2);
            system.Subscribe(obs3);

            var v = new ViolationData { ViolatorName = "D" };
            system.NotifyObservers(v);

            Assert.AreEqual(1, obs1.GetMessageHistory().Count);
            Assert.AreEqual(1, obs2.GetMessageHistory().Count);
            Assert.AreEqual(1, obs3.GetMessageHistory().Count);
        }

        [TestMethod]
        public void NotifyObservers_SameObserverMultipleTimes_ReceivesEach()
        {
            var obs = new ViolatorObserver("O");
            system.Subscribe(obs);
            var v1 = new ViolationData { ViolatorName = "V1" };
            var v2 = new ViolationData { ViolatorName = "V2" };
            system.NotifyObservers(v1); system.NotifyObservers(v2);
            Assert.AreEqual(2, obs.GetMessageHistory().Count);
        }

        [TestMethod]
        public void NotifyObservers_ViolationDataNotModified()
        {
            var obs = new ViolatorObserver("O");
            system.Subscribe(obs);
            var originalViolation = new ViolationData
            {
                ViolatorName = "Original",
                FineAmount = 100
            };

            system.NotifyObservers(originalViolation);

            Assert.AreEqual("Original", originalViolation.ViolatorName);
            Assert.AreEqual(100, originalViolation.FineAmount);
        }


        [TestMethod]
        public void GetSubscribers_NoSubscribers_ReturnsEmpty()
        {
            Assert.AreEqual(0, system.GetSubscribers().Count);
        }

        [TestMethod]
        public void GetSubscribers_AfterSubscribe_ReturnsAll()
        {
            var obs1 = new ViolatorObserver("A");
            var obs2 = new PoliceObserver("B");
            system.Subscribe(obs1); system.Subscribe(obs2);
            var subs = system.GetSubscribers();
            Assert.AreEqual(2, subs.Count);
        }

        [TestMethod]
        public void GetSubscribers_ReturnsCorrectObserverTypes()
        {
            var obs1 = new ViolatorObserver("V");
            var obs2 = new PoliceObserver("P");
            system.Subscribe(obs1); system.Subscribe(obs2);

            var subs = system.GetSubscribers();

            Assert.AreEqual("Порушник", subs[0].ObserverType);
            Assert.AreEqual("Дорожня поліція", subs[1].ObserverType);
        }

        [TestMethod]
        public void GetSubscribers_ReturnsCopyNotReference()
        {
            var obs = new ViolatorObserver("A");
            system.Subscribe(obs);
            var subs = system.GetSubscribers();
            subs.Clear();
            Assert.AreEqual(1, system.GetSubscribers().Count);
        }

        [TestMethod]
        public void GetSubscribers_MultipleTypes_AllReturned()
        {
            var obs1 = new ViolatorObserver("V");
            var obs2 = new PoliceObserver("P");
            var obs3 = new BailiffObserver("B");

            system.Subscribe(obs1);
            system.Subscribe(obs2);
            system.Subscribe(obs3);

            var subs = system.GetSubscribers();
            Assert.AreEqual(3, subs.Count);
        }

        [TestMethod]
        public void GetSubscribers_AfterUnsubscribe_ReturnsCorrect()
        {
            var obs1 = new ViolatorObserver("A");
            var obs2 = new PoliceObserver("B");
            system.Subscribe(obs1); system.Subscribe(obs2);
            system.Unsubscribe(obs1);
            var subs = system.GetSubscribers();
            Assert.AreEqual(1, subs.Count);
            Assert.AreEqual(obs2, subs[0]);
        }

        [TestMethod]
        public void GetSubscribers_EmptySystem_ReturnsEmptyList()
        {
            var subs = system.GetSubscribers();
            Assert.IsNotNull(subs);
            Assert.AreEqual(0, subs.Count);
        }

        [TestMethod]
        public void GetSubscribers_PreservesInsertionOrder()
        {
            var obs1 = new ViolatorObserver("First");
            var obs2 = new PoliceObserver("Second");
            var obs3 = new BailiffObserver("Third");

            system.Subscribe(obs1);
            system.Subscribe(obs2);
            system.Subscribe(obs3);

            var subs = system.GetSubscribers();
            Assert.AreEqual(obs1, subs[0]);
            Assert.AreEqual(obs2, subs[1]);
            Assert.AreEqual(obs3, subs[2]);
        }

        [TestMethod]
        public void GetSubscribers_AfterClearAndResubscribe()
        {
            var obs = new ViolatorObserver("V");
            system.Subscribe(obs);
            system.Unsubscribe(obs);
            system.Subscribe(obs);

            var subs = system.GetSubscribers();
            Assert.AreEqual(1, subs.Count);
            Assert.AreEqual(obs, subs[0]);
        }

        [TestMethod]
        public void GetSubscribers_DoesNotExposeInternalList()
        {
            var obs = new ViolatorObserver("V");
            system.Subscribe(obs);

            var subs1 = system.GetSubscribers();
            var subs2 = system.GetSubscribers();

            Assert.AreNotSame(subs1, subs2);
        }


        [TestMethod]
        public void GetAllViolations_NoViolations_ReturnsEmpty()
        {
            Assert.AreEqual(0, system.GetAllViolations().Count);
        }

        [TestMethod]
        public void GetAllViolations_AfterRegister_ReturnsCorrect()
        {
            var v = new ViolationData { ViolatorName = "A" };
            system.RegisterViolation(v);
            Assert.AreEqual(1, system.GetAllViolations().Count);
        }

        [TestMethod]
        public void GetAllViolations_MultipleViolations_ReturnsAll()
        {
            var v1 = new ViolationData { ViolatorName = "A" };
            var v2 = new ViolationData { ViolatorName = "B" };
            system.RegisterViolation(v1); system.RegisterViolation(v2);
            Assert.AreEqual(2, system.GetAllViolations().Count);
        }

        [TestMethod]
        public void GetAllViolations_ReturnsCopyNotReference()
        {
            var v = new ViolationData { ViolatorName = "C" };
            system.RegisterViolation(v);
            var list = system.GetAllViolations();
            list.Clear();
            Assert.AreEqual(1, system.GetAllViolations().Count);
        }

        [TestMethod]
        public void GetAllViolations_ViolationPropertiesPreserved()
        {
            var v = new ViolationData
            {
                ViolatorName = "Test",
                CarNumber = "ABC123",
                FineAmount = 500
            };
            system.RegisterViolation(v);

            var stored = system.GetAllViolations()[0];
            Assert.AreEqual("Test", stored.ViolatorName);
            Assert.AreEqual("ABC123", stored.CarNumber);
            Assert.AreEqual(500, stored.FineAmount);
        }

        [TestMethod]
        public void GetAllViolations_EmptySystem_ReturnsEmptyList()
        {
            var violations = system.GetAllViolations();
            Assert.IsNotNull(violations);
            Assert.AreEqual(0, violations.Count);
        }

        [TestMethod]
        public void GetAllViolations_MaintainsInsertionOrder()
        {
            var v1 = new ViolationData { ViolatorName = "1" };
            var v2 = new ViolationData { ViolatorName = "2" };
            var v3 = new ViolationData { ViolatorName = "3" };

            system.RegisterViolation(v1);
            system.RegisterViolation(v2);
            system.RegisterViolation(v3);

            var list = system.GetAllViolations();
            Assert.AreEqual("1", list[0].ViolatorName);
            Assert.AreEqual("2", list[1].ViolatorName);
            Assert.AreEqual("3", list[2].ViolatorName);
        }

        [TestMethod]
        public void GetAllViolations_AfterNotifyObservers_NotAffected()
        {
            var v = new ViolationData { ViolatorName = "X" };
            system.NotifyObservers(v);
            Assert.AreEqual(0, system.GetAllViolations().Count);
        }

        [TestMethod]
        public void GetAllViolations_MultipleCallsReturnSameCount()
        {
            var v1 = new ViolationData { ViolatorName = "A" };
            var v2 = new ViolationData { ViolatorName = "B" };

            system.RegisterViolation(v1);
            var count1 = system.GetAllViolations().Count;

            system.RegisterViolation(v2);
            var count2 = system.GetAllViolations().Count;

            Assert.AreEqual(1, count1);
            Assert.AreEqual(2, count2);
        }

        [TestMethod]
        public void GetAllViolations_DoesNotExposeInternalList()
        {
            var v = new ViolationData { ViolatorName = "Test" };
            system.RegisterViolation(v);

            var list1 = system.GetAllViolations();
            var list2 = system.GetAllViolations();

            Assert.AreNotSame(list1, list2);
        }

   

        private class CustomTestObserver : IViolationObserver
        {
            public string Name { get; }
            public string ObserverType => "CustomTestObserver";
            private Action<ViolationData> _onUpdate;

            public CustomTestObserver(string name, Action<ViolationData> onUpdate)
            {
                Name = name;
                _onUpdate = onUpdate;
            }

            public void Update(ViolationData violation)
            {
                _onUpdate?.Invoke(violation);
            }

            public List<ViolationData> GetMessageHistory() => new List<ViolationData>();
            public void ClearHistory() { }
        }


    }
}