using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The second stretch of the night for two: the list, and its places on the plan. Free floor and ways are measured by tools/story/check_coop2.py.</summary>
    public sealed class CoopNight2Tests
    {
        static readonly string[] Ids = { "co2.01_one_for_the_other", "co2.02_hold_my_hand", "co2.03_one_hollow", "co2.04_the_drum", "co2.05_four_feet", "co2.06_how_heavy", "co2.07_pass_him_on", "co2.08_one_breath" };
        [Test] public void EightScenesInOrderAndTheSavesOfTheList() { var b = new CoopNight2().Beats().ToList(); Assert.AreEqual(Ids, b.Select(x => x.Id).ToArray()); foreach (var x in b) Assert.AreEqual(Beats.Checkpoints.Contains(x.Id), x.Checkpoint, x.Id); }
        [Test] public void EveryPlaceLiesInARoomOfTheLargeMall()
        {
            var l = Malls.All.First(m => m.Item2.Rooms.ContainsKey("mannequin_storage") && m.Item2.Rooms.ContainsKey("svc_b_n")).Item2; int n = 0;
            foreach (var f in typeof(CoopNight2).GetFields(BindingFlags.Static | BindingFlags.NonPublic)) { var all = f.FieldType == typeof(Vector3) && f.IsInitOnly ? new[] { (Vector3)f.GetValue(null) } : f.FieldType == typeof(Vector3[]) && f.IsInitOnly ? (Vector3[])f.GetValue(null) : Array.Empty<Vector3>(); foreach (var p in all) { n++; Assert.IsNotNull(l.RoomAt(p + Vector3.up * .3f), $"{f.Name} {p}"); } } Assert.Greater(n, 60);
        }
        [Test] public void WhatTheScenesAskForIsOnThePlan()
        {
            var l = Malls.All.First(m => m.Item2.Rooms.ContainsKey("mannequin_storage") && m.Item2.Rooms.ContainsKey("svc_b_n")).Item2;
            foreach (var a in new[] { "exit_corridor_start", "stairs_g_door", "stairs_f_door", "storage_door", "workshop_center", "chapel_door", "chapel_center", "loading_center", "food_center", "gallery_w", "corridor_g_w", "photo_booth_inside", "hide_photo_booth" }) Assert.IsTrue(l.TryGet(a, out _), a);
            foreach (var s in new[] { "btn_svc_f", "btn_svc_g" }) Assert.IsTrue(l.Switches.TryGetValue(s, out var d) && d.At.Count > 0, s); foreach (var d in new[] { "d_storage", "d_stor_n", "d_work2", "d_chapel", "d_loading", "d_stage" }) Assert.IsTrue(l.Doors.ContainsKey(d), d); Assert.IsTrue(l.Items.ContainsKey("winding_handle"));
        }
    }
}
