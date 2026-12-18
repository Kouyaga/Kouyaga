[← back to leo’s profile](https://github.com/Kouyaga)

![Leonardo, @Kouyaga — C#, .NET and AWS. A developer and a white cat watch the moon over a lake in pixel art.](./assets/moonrise.png)

## <img src="./assets/gamepad.svg" width="28" alt=""> lua’s side quest

lua found a crystal. she also found a way to send the same pickup twice.

![Lua the cat picks up a crystal. Two messages with the same ID, 42, reach the server. The score shows a single crystal.](./assets/one-crystal.svg)

**one crystal, two messages. how many points does she get?**

<details>
<summary>see what happens in C#</summary>

one point. i give every crystal a unique ID for the round and only award a point when `TryAdd` returns `true`.

```csharp
var claims =
    new Dictionary<int, string>();

claims.TryAdd(42, "Lua"); // true
claims.TryAdd(42, "Lua"); // false
claims.TryAdd(42, "Leo"); // false

Console.WriteLine(claims[42]); // Lua
```

lua keeps crystal #42. sending the same pickup again leaves the score alone, and i can’t sneak in and claim it either.

that’s **idempotency**. it’s the same idea behind retrying a request without placing a second order.

here, one server handles pickups one at a time. if several servers could award points, i’d enforce a unique constraint on `(round_id, crystal_id)` in the database and record the pickup and the point in one transaction.

</details>

[more of my code ↗](https://github.com/Kouyaga?tab=repositories)
