using System;
using System.Collections.Generic;
using System.Globalization;
using InnerNet;
using MiraAPI.Utilities.Assets;
using NewMod.Components.ScreenEffects;
using NewMod.Components.ScreenEffects.Effects;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace NewMod.Components;

[RegisterInIl2Cpp]
public sealed class AbsoluteZero(IntPtr ptr) : MonoBehaviour(ptr)
{
    public const float PixelsPerUnit = 48f;
    public static readonly int AmountProperty = Shader.PropertyToID("_Amount");
    public static readonly Dictionary<MapNames, (Vector2 Minimum, float[] Depths)> Maps = new()
    {
        [MapNames.Skeld] = (new Vector2(-25f, -19f), [0.05f]),
        [MapNames.MiraHQ] = (new Vector2(-13f, -5f), [0.05f]),
        [MapNames.Polus] = (new Vector2(-1f, -28f), [0.05f, -0.0208f, -0.015f, -0.0001f]),
        [MapNames.Dleks] = (new Vector2(-21f, -19f), [0.05f]),
        [MapNames.Airship] = (new Vector2(-27f, -19f), [0.05f, -0.0011f, 4.899f]),
        [MapNames.Fungle] = (new Vector2(-26f, -21f), [0.05f, 0.0119f, 0.0099f, 1.0999f]),
    };

    public readonly List<Sprite> Sprites = [];
    public Material IceMaterial;
    public FrozenGlassEffect Glass;
    public float Radius;
    public float Duration = 6f;
    public float FreezeDuration = 1.2f;
    public float MeltDuration = 1.4f;
    public float Age;
    public float Amount;
    public float MeltElapsed;
    public float MeltFrom;
    public bool Melting;

    public static AbsoluteZero Create(Vector2 position, float duration)
    {
        var ship = ShipStatus.Instance;
        if (!ship || MeetingHud.Instance || ExileController.Instance)
            return null;

        var mapName = ship.SpawnId switch
        {
            0 => MapNames.Skeld,
            5 => MapNames.MiraHQ,
            6 => MapNames.Polus,
            7 => MapNames.Dleks,
            8 => MapNames.Airship,
            13 => MapNames.Fungle,
            _ => (MapNames)(-1),
        };
        if (!Maps.TryGetValue(mapName, out var map))
            return null;

        var current = ship.GetComponentInChildren<AbsoluteZero>();
        if (current)
            return current;

        var shader = NewModAsset.FrozenDominionShader.LoadAsset();
        var go = new GameObject(nameof(AbsoluteZero));
        go.transform.position = position;
        go.transform.SetParent(ship.transform, true);
        var effect = go.AddComponent<AbsoluteZero>();
        effect.Duration = Mathf.Max(0f, duration);
        effect.IceMaterial = new Material(shader);
        effect.IceMaterial.SetFloat(AmountProperty, 0f);
        effect.Glass = Camera.main.AddScreenEffect<FrozenGlassEffect>();
        effect.Glass.Source = effect;
        effect.Glass.RecoveryDuration = effect.MeltDuration;
        effect.IceMaterial.SetFloat(Shader.PropertyToID("_EffectTime"), effect.Glass.AnimationTime);
        for (var i = 0; i < map.Depths.Length; i++)
        {
            var texture = new LoadableBundleAsset<Texture2D>($"Assets/Texture2D/FrozenDominion/{mapName}{i.ToString(CultureInfo.InvariantCulture)}.png", NewModAsset.Bundle).LoadAsset();
            effect.AddLayer(texture, position, map.Minimum, map.Depths[i]);
        }
        effect.Radius += 1.6f * Mathf.Max(0.02f, effect.IceMaterial.GetFloat(Shader.PropertyToID("_EdgeSoftness")));
        effect.IceMaterial.SetFloat(Shader.PropertyToID("_Radius"), effect.Radius);
        return effect;
    }

    public void AddLayer(Texture2D texture, Vector2 origin, Vector2 minimum, float depth)
    {
        var size = new Vector2(texture.width, texture.height) / PixelsPerUnit;
        var offset = origin - minimum;
        var farthestCorner = new Vector2(Mathf.Max(Mathf.Abs(offset.x), Mathf.Abs(size.x - offset.x)), Mathf.Max(Mathf.Abs(offset.y), Mathf.Abs(size.y - offset.y)));
        Radius = Mathf.Max(Radius, farthestCorner.magnitude);
        var rect = new Rect(0f, 0f, texture.width, texture.height);
        var pivot = new Vector2(offset.x / size.x, offset.y / size.y);
        var sprite = Sprite.Create(texture, rect, pivot, PixelsPerUnit, 0, SpriteMeshType.FullRect);
        Sprites.Add(sprite);
        var layer = new GameObject("FrozenFloor");
        layer.transform.SetParent(transform, false);
        layer.transform.position = new Vector3(origin.x, origin.y, depth);
        var renderer = layer.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sharedMaterial = IceMaterial;
        renderer.spriteSortPoint = SpriteSortPoint.Pivot;
    }

    public void Update()
    {
        if (MeetingHud.Instance || ExileController.Instance || AmongUsClient.Instance.GameState == InnerNetClient.GameStates.Ended)
            Melt();

        Age += Time.deltaTime;
        if (!Melting && Age >= FreezeDuration + Duration)
            Melt();

        if (Melting)
        {
            MeltElapsed += Time.deltaTime;
            Amount = Mathf.SmoothStep(MeltFrom, 0f, MeltElapsed / Mathf.Max(0.01f, MeltDuration));
            if (MeltElapsed >= MeltDuration)
            {
                Remove();
                return;
            }
        }
        else
        {
            Amount = Mathf.SmoothStep(0f, 1f, Age / Mathf.Max(0.01f, FreezeDuration));
        }

        IceMaterial.SetFloat(AmountProperty, Amount);
    }

    public void Melt()
    {
        if (Melting)
            return;
        Melting = true;
        MeltFrom = Amount;
        MeltElapsed = 0f;
    }

    public void Remove()
    {
        gameObject.SetActive(false);
        Destroy(gameObject);
    }

    public void OnDestroy()
    {
        if (Glass != null && Glass.Source == this)
            Glass.Source = null;
        foreach (var sprite in Sprites)
            Destroy(sprite);
        Sprites.Clear();
        if (IceMaterial)
            Destroy(IceMaterial);
    }

    public static void MeltAll()
    {
        if (!ShipStatus.Instance)
            return;
        foreach (var effect in ShipStatus.Instance.GetComponentsInChildren<AbsoluteZero>())
            effect.Melt();
    }

    public static void ClearAll()
    {
        if (!ShipStatus.Instance)
            return;
        foreach (var effect in ShipStatus.Instance.GetComponentsInChildren<AbsoluteZero>())
            effect.Remove();
    }
}
