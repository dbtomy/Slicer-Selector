# Slicer Selector

Aplicativo para Windows que escolhe automaticamente qual slicer abrir ao iniciar um arquivo `.3mf`. A seleção é feita comparando o final do nome do arquivo com regras de sufixo configuradas pelo usuário.

## Como funciona

- Arquivos cujo nome termina em `_KobraX` podem ser enviados ao Slicer Next.
- Arquivos cujo nome termina em `_Creator5` podem ser enviados ao Flash Studio.
- Arquivos que não correspondem a uma regra são enviados ao slicer padrão, por exemplo, o Creality Print.
- A comparação dos sufixos não diferencia maiúsculas de minúsculas. Se mais de uma regra corresponder, o sufixo mais longo tem prioridade.
- Você pode adicionar quantos sufixos quiser pela interface, associando cada um ao executável de um slicer. Assim, é possível criar regras para outros modelos de impressora ou fluxos de trabalho, sem alterar o código.

Os caminhos dos slicers não vêm predefinidos: configure o caminho de cada executável na interface do programa.

## Configuração

1. Execute o **Slicer Selector**.
2. Em **Slicer padrão (Creality Print)**, selecione o executável do slicer que será usado quando não houver uma regra correspondente.
3. Na tabela de regras, informe o sufixo e o executável para cada slicer. Os sufixos `_KobraX` e `_Creator5` são oferecidos como exemplos iniciais.
4. Use **Adicionar sufixo**, **Remover selecionado** e **Procurar executável...** para editar as regras.
5. Clique em **Salvar**.

A configuração é salva em:

```text
%APPDATA%\SlicerSelector\settings.json
```

Exemplo de nomes reconhecidos:

```text
suporte_KobraX.3mf     -> regra _KobraX
projeto_Creator5.3mf   -> regra _Creator5
peca.3mf               -> slicer padrão
```

## Tornar o programa a opção de abertura para `.3mf`

1. Clique em **Registrar .3mf**. Isso registra o Slicer Selector no Windows como aplicativo compatível e abre as configurações de aplicativos padrão.
2. Nas configurações do Windows, associe a extensão `.3mf` ao **Slicer Selector**.

O Windows exige que o usuário confirme a associação; o programa não altera o aplicativo padrão silenciosamente. Depois de escolhido como padrão, abrir um `.3mf` pelo Explorador de Arquivos inicia o slicer correspondente à regra.

**Remover associação** remove o registro do Slicer Selector da lista de opções para `.3mf`. Isso não altera a associação padrão atual do Windows. Se o Slicer Selector ainda estiver definido como padrão, escolha outro aplicativo nas configurações do Windows.

## Compilar

Requisitos:

- Windows
- .NET 10 SDK
- Visual Studio com a carga de trabalho **Desenvolvimento para desktop com .NET**, ou a CLI do .NET

Na raiz do repositório, execute:

```powershell
dotnet build .\SlicerSelector\SlicerSelector.csproj
```

Para iniciar a interface durante o desenvolvimento:

```powershell
dotnet run --project .\SlicerSelector\SlicerSelector.csproj
```

O aplicativo também aceita o caminho de um `.3mf` como argumento, como ocorre quando o Windows abre um arquivo associado:

```powershell
SlicerSelector.exe "C:\Modelos\projeto_KobraX.3mf"
```

## Tecnologias

- C#
- .NET 10
- Windows Forms
