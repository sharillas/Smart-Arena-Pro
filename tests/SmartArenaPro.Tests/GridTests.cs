using System.IO;
using SmartArenaPro.Core.Models;
using SmartArenaPro.Core.Services;
using Xunit;

namespace SmartArenaPro.Tests;

public class GridTests
{
    private static Cue Clip(string name, int layer = 0) =>
        new() { Name = name, FilePath = $"C:\\media\\{name}.mp4", Layer = layer };

    [Fact]
    public void ClipsOn_returns_only_that_layer_in_list_order()
    {
        var pl = new Playlist();
        pl.Add(Clip("a", 0));
        pl.Add(Clip("b", 1));
        pl.Add(Clip("c", 0));
        pl.Add(Clip("d", 1));

        var l0 = pl.ClipsOn(0).Select(c => c.Name).ToList();
        var l1 = pl.ClipsOn(1).Select(c => c.Name).ToList();

        Assert.Equal(new[] { "a", "c" }, l0);
        Assert.Equal(new[] { "b", "d" }, l1);
    }

    [Fact]
    public void ClipsOn_ignores_groups()
    {
        var pl = new Playlist();
        var g = Clip("grupo");
        g.IsGroup = true;
        pl.Add(g);
        pl.Add(Clip("x", 0));

        Assert.Single(pl.ClipsOn(0));
        Assert.Equal("x", pl.ClipsOn(0)[0].Name);
    }

    [Fact]
    public void MoveToLayer_without_target_appends_to_end_of_layer()
    {
        var pl = new Playlist();
        var a = Clip("a", 0);
        var b = Clip("b", 1);
        var c = Clip("c", 1);
        pl.Add(a);
        pl.Add(b);
        pl.Add(c);

        pl.MoveToLayer(a, 1);

        Assert.Equal(new[] { "b", "c", "a" }, pl.ClipsOn(1).Select(x => x.Name));
        Assert.Empty(pl.ClipsOn(0));
        Assert.Equal(1, a.Layer);
    }

    [Fact]
    public void MoveToLayer_before_target_inserts_before_it()
    {
        var pl = new Playlist();
        var a = Clip("a", 0);
        var b = Clip("b", 1);
        var c = Clip("c", 1);
        pl.Add(a);
        pl.Add(b);
        pl.Add(c);

        pl.MoveToLayer(a, 1, c);

        Assert.Equal(new[] { "b", "a", "c" }, pl.ClipsOn(1).Select(x => x.Name));
    }

    [Fact]
    public void Layer_is_clamped_to_0_to_4()
    {
        var c = Clip("x");
        c.Layer = 9;
        Assert.Equal(4, c.Layer);
        c.Layer = -3;
        Assert.Equal(0, c.Layer);
    }

    [Fact]
    public void Project_roundtrip_keeps_layer()
    {
        var dir = Path.Combine(Path.GetTempPath(), "sap-grid-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var path = Path.Combine(dir, "show.smartarena.json");
            var pl = new Playlist();
            pl.Add(Clip("a", 0));
            pl.Add(Clip("b", 3));
            ProjectStore.Save(pl, path);

            var back = new Playlist();
            ProjectStore.Load(back, path);

            Assert.Equal(0, back.Cues[0].Layer);
            Assert.Equal(3, back.Cues[1].Layer);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    [Fact]
    public void Old_project_without_layer_loads_on_layer_0()
    {
        var dir = Path.Combine(Path.GetTempPath(), "sap-grid-old-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var path = Path.Combine(dir, "old.smartarena.json");
            // formato antes da grelha: sem campo "Layer"
            var json = """
            {"Cues":[{"Id":"8c1a2f0e-1111-4a6b-9d2e-000000000001","Name":"velho","FilePath":"C:\\media\\velho.mp4",
            "End":"HoldLastFrame","FadeInSeconds":0.5,"FadeOutSeconds":0.5,"Volume":1,
            "IsGroup":false,"IsExpanded":true,"ParentId":null,"LoopGroup":false,
            "FadeType":"Cross","Output":0}],"OutputDevice":"","OutputRefresh":0,"Layers":null}
            """;
            File.WriteAllText(path, json);

            var pl = new Playlist();
            ProjectStore.Load(pl, path);

            Assert.Single(pl.Cues);
            Assert.Equal(0, pl.Cues[0].Layer);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }
}
