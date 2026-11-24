using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class RelicRunnerSceneTests
{
    [Test]
    public void SavedSampleHasSeparateRoutesToCoinsAndHazard()
    {
        var previous = SceneManager.GetActiveScene();
        string path = "Assets/Scenes/Test-" + Guid.NewGuid().ToString("N") + ".unity";
        Scene sample = default;
        try
        {
            sample = RelicRunnerScene.CreateSample(path, NewSceneMode.Additive);
            Assert.Throws<System.IO.IOException>(() => RelicRunnerScene.CreateSample(path, NewSceneMode.Additive));
            EditorSceneManager.CloseScene(sample, true);
            sample = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            var roots = sample.GetRootGameObjects();
            var player = roots.Single(root => root.CompareTag("Player"));
            var coins = roots.Where(root => root.GetComponent<Collectible>() != null).ToArray();
            var hazard = roots.Single(root => root.GetComponent<Hazard>() != null);
            Assert.That(coins.Length, Is.EqualTo(5));
            Assert.That(player.GetComponent<PlayerController>(), Is.Not.Null);
            Assert.That(player.GetComponent<Rigidbody2D>().gravityScale, Is.Zero);
            Assert.That(player.GetComponent<BoxCollider2D>().isTrigger, Is.False);
            Assert.That(coins.All(coin => coin.transform.position.x > player.transform.position.x), Is.True);
            Assert.That(hazard.transform.position.x, Is.LessThan(player.transform.position.x));
            foreach (var target in coins.Append(hazard))
            {
                Assert.That(target.GetComponent<BoxCollider2D>().isTrigger, Is.True);
                Assert.That(target.GetComponent<SpriteRenderer>().sprite, Is.Not.Null);
            }
            var manager = roots.Single(root => root.GetComponent<GameManager>() != null);
            var buttons = roots.SelectMany(root => root.GetComponentsInChildren<Button>()).ToDictionary(button => button.name);
            Assert.That(buttons["Start"].onClick.GetPersistentTarget(0), Is.EqualTo(manager.GetComponent<GameManager>()));
            Assert.That(buttons["Start"].onClick.GetPersistentMethodName(0), Is.EqualTo(nameof(GameManager.StartGame)));
            Assert.That(buttons["Restart"].onClick.GetPersistentTarget(0), Is.EqualTo(manager.GetComponent<SampleControls>()));
            Assert.That(buttons["Restart"].onClick.GetPersistentMethodName(0), Is.EqualTo(nameof(SampleControls.Restart)));
            Assert.That(roots.Single(root => root.CompareTag("MainCamera")).GetComponent<Camera>().orthographic, Is.True);
        }
        finally
        {
            if (sample.IsValid() && sample.isLoaded) EditorSceneManager.CloseScene(sample, true);
            if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
            AssetDatabase.DeleteAsset(path);
        }
    }
}
