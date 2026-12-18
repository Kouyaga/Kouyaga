[← back to leo’s profile](https://github.com/Kouyaga)

## <img src="./assets/gamepad.svg" width="28" alt=""> C# side quest

you pick up crystal #42. the server gets the message twice.

![Two pickup messages for crystal 42 reach the same server. The score is hidden.](./assets/one-crystal.svg)

**did you just find an infinite points glitch?**

```csharp
var seen = new HashSet<int>();

seen.Add(42);
seen.Add(42);

Console.WriteLine(seen.Count);
```

<details>
<summary>check your score</summary>

**1 point.** nice try :p

the first `Add(42)` returns `true`. the second returns `false` because the set already contains that ID. the score is the number of unique crystals you picked up this round.

that’s **idempotency**. replaying the same pickup leaves the score unchanged.

</details>

### try it yourself

save [SideQuest.cs](./SideQuest.cs) and run it with the .NET 10 SDK. try a different order or sneak in a few more copies of #42.

```sh
dotnet SideQuest.cs
dotnet SideQuest.cs 42 7 42
```

[more of my code ↗](https://github.com/Kouyaga?tab=repositories)
