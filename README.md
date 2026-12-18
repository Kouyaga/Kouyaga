![Leonardo, @Kouyaga — C#, .NET e AWS. Em pixel art, um programador e uma gata branca observam a lua sobre o lago.](./assets/moonrise.png)

<p align="right"><strong>Português</strong> &nbsp;·&nbsp; <a href="https://github.com/Kouyaga/Kouyaga/blob/main/README.en.md" lang="en">English</a></p>

Sou o **Leonardo**, desenvolvedor sênior em **C# e .NET**, com experiência em **AWS**. Fiz pós-graduação em **.NET com Cloud**, com foco em **Azure e AWS**.

Gosto de pensar nos casos em que até um sucesso parece uma falha. A API criou o pedido, mas a conexão caiu antes de a resposta chegar. **Como tentar de novo sem criar outro pedido?**

## <img src="./assets/gamepad.svg" width="28" alt=""> Em jogos, ainda estou no tutorial

Comecei a criar jogos em **Unity** por hobby. Levei o C# comigo e a mesma pergunta apareceu em outra fase.

![A gata Lua pega um cristal. Duas mensagens com o mesmo identificador, 42, chegam ao servidor. O placar registra um único cristal.](./assets/one-crystal.svg)

A Lua pegou o cristal **#42**. O servidor recebeu a mesma mensagem **duas vezes**. Como dar só um ponto à gata?

<details>
<summary><strong>Ver a solução em C#</strong></summary>

Cada cristal tem um ID único na rodada. Uso esse ID como chave e só concedo o ponto quando `TryAdd` retorna `true`.

```csharp
var claims =
    new Dictionary<int, string>();

claims.TryAdd(42, "Lua"); // true
claims.TryAdd(42, "Lua"); // false
claims.TryAdd(42, "Leo"); // false

Console.WriteLine(claims[42]); // Lua
```

O cristal continua com a Lua, mesmo que eu tente pegá-lo também. Repetir a coleta não muda o placar. Essa é a ideia da **idempotência**.

Aqui, um único servidor processa as coletas em sequência. Se vários servidores pudessem conceder pontos, eu garantiria a unicidade de `(rodada, cristal)` no banco e registraria a coleta e o ponto na mesma transação.

</details>

[Explorar meus repositórios →](https://github.com/Kouyaga?tab=repositories)
