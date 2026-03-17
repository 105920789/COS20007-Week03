using NUnit.Framework;
using System;
using System.Collections.Generic;
using SwinAdventure;

namespace SwinAdventureTest
{
    public class IdentifiableObjectTest
    {
        public IdentifiableObject myPlayer;

        [SetUp]
        public void Setup()
        {
            myPlayer = new IdentifiableObject(new string[] { "player", "me" });
        }

        [Test]
        public void TestAreYou()
        {
            Assert.That(myPlayer.AreYou("player"), Is.True);
            Assert.That(myPlayer.AreYou("me"), Is.True);
        }
        [Test]
        public void TestNotAreYou()
        {
            Assert.That(myPlayer.AreYou("alien"), Is.False);
            Assert.That(myPlayer.AreYou("you"), Is.False);
        }
    }
}