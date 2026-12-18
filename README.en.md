![Leonardo, @Kouyaga — C#, .NET and AWS. A developer and a white cat watch the moon over a lake in pixel art.](./assets/moonrise.png)

<p align="right"><a href="https://github.com/Kouyaga" lang="pt-BR">Português</a> &nbsp;·&nbsp; <strong>English</strong></p>

I'm **Leonardo**, a senior **C# and .NET** developer with experience in **AWS**. I completed a postgraduate program in **.NET and cloud computing**, focused on **Azure and AWS**.

I like thinking about the cases where success looks like failure. The API created an order, but the connection dropped before the response arrived. **How do you retry without placing a second order?**

## <img src="./assets/gamepad.svg" width="28" alt=""> Still in the game dev tutorial

I started making games in **Unity** for fun. I brought C# with me, and the same question showed up on a different level.

![Lua the cat picks up a crystal. Two messages with the same ID, 42, reach the server. The score shows a single crystal.](./assets/one-crystal.svg)

Lua the cat picked up crystal **#42**. The server got the same message **twice**. How do we give her just one point?

<details>
<summary><strong>See the C# solution</strong></summary>

Each crystal has a unique ID for the round. I use that ID as the key and award a point only when `TryAdd` returns `true`.

```csharp
var claims =
    new Dictionary<int, string>();

claims.TryAdd(42, "Lua"); // true
claims.TryAdd(42, "Lua"); // false
claims.TryAdd(42, "Leo"); // false

Console.WriteLine(claims[42]); // Lua
```

Lua keeps the crystal even if I try to grab it too. Replaying her pickup leaves the score unchanged. That's **idempotency**.

Here, one server processes pickups in sequence. If several servers could award points, I'd enforce a unique constraint on `(round, crystal)` in the database and record the pickup and the point in the same transaction.

</details>

[Explore my repositories →](https://github.com/Kouyaga?tab=repositories)
