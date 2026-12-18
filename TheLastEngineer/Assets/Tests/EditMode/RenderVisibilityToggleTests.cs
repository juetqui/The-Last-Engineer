using NUnit.Framework;
using UnityEngine;

public class RenderVisibilityToggleTests
{
    private GameObject _root;
    private MeshRenderer _renderer;
    private Light _light;

    [SetUp]
    public void SetUp()
    {
        _root = new GameObject("Root");

        var mesh = new GameObject("Mesh");
        mesh.transform.SetParent(_root.transform);
        _renderer = mesh.AddComponent<MeshRenderer>();

        var lamp = new GameObject("Lamp");
        lamp.transform.SetParent(_root.transform);
        _light = lamp.AddComponent<Light>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_root);
    }

    [Test]
    public void Hide_TurnsOffChildRenderersAndLights()
    {
        var toggle = new RenderVisibilityToggle(_root);

        toggle.Hide();

        Assert.That(toggle.IsHidden, Is.True);
        Assert.That(_renderer.enabled, Is.False);
        Assert.That(_light.enabled, Is.False);
    }

    [Test]
    public void Show_AfterHide_TurnsThemBackOn()
    {
        var toggle = new RenderVisibilityToggle(_root);
        toggle.Hide();

        toggle.Show();

        Assert.That(toggle.IsHidden, Is.False);
        Assert.That(_renderer.enabled, Is.True);
        Assert.That(_light.enabled, Is.True);
    }

    [Test]
    public void Show_KeepsOffWhatWasAlreadyOffBeforeHide()
    {
        _light.enabled = false;
        var toggle = new RenderVisibilityToggle(_root);
        toggle.Hide();

        toggle.Show();

        Assert.That(_light.enabled, Is.False);
        Assert.That(_renderer.enabled, Is.True);
    }

    [Test]
    public void Show_WithoutHide_ChangesNothing()
    {
        _renderer.enabled = false;
        var toggle = new RenderVisibilityToggle(_root);

        toggle.Show();

        Assert.That(_renderer.enabled, Is.False);
        Assert.That(toggle.IsHidden, Is.False);
    }

    [Test]
    public void Hide_Twice_ThenShow_RestoresEverything()
    {
        var toggle = new RenderVisibilityToggle(_root);
        toggle.Hide();

        toggle.Hide();
        toggle.Show();

        Assert.That(_renderer.enabled, Is.True);
        Assert.That(_light.enabled, Is.True);
    }

    [Test]
    public void Show_AfterChildDestroyed_DoesNotThrow()
    {
        var toggle = new RenderVisibilityToggle(_root);
        toggle.Hide();
        Object.DestroyImmediate(_renderer.gameObject);

        Assert.DoesNotThrow(() => toggle.Show());
        Assert.That(_light.enabled, Is.True);
    }

    [Test]
    public void New_WithNullRoot_HideAndShowDoNotThrow()
    {
        var toggle = new RenderVisibilityToggle(null);

        Assert.DoesNotThrow(() => toggle.Hide());
        Assert.DoesNotThrow(() => toggle.Show());
    }
}
