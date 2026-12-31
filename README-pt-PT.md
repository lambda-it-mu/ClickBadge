# <img src="ClickBadge.svg" width="48" height="48" align="middle" alt=""> ClickBadge

[Français](README.md) · [English (United States)](README-en-US.md) · [Español (España)](README-es-ES.md) · [Deutsch (Deutschland)](README-de-DE.md)

Documente um procedimento, assinale os cliques e oculte os dados sensíveis antes de partilhar as capturas.

[Windows x64](https://github.com/lambda-it-mu/ClickBadge/releases/latest) · [Guia do utilizador](Guide-pt-PT.md) · [HTML](Guide-pt-PT.html) · [CHANGELOG](CHANGELOG.md) · [GNU GPL v3](LICENSE)

## Primeiros passos

1. No Windows 11 x64 com .NET Framework 4.8 ou posterior, extraia todo o ZIP portátil para uma pasta local com permissão de escrita. Mantenha as imagens e as páginas HTML junto de `ClickBadge.exe`.
2. Abra a [página de treino](Essai-pt-PT.html) num navegador, inicie o ClickBadge e escolha a janela do navegador. Selecione **Janela inteira** e clique em **Pré-visualizar**.
3. Confirme o enquadramento. Clique em **Iniciar** e volte ao navegador. Use os cliques automáticos ou os atalhos. Para abrir um menu de contexto, clique com o botão direito e aguarde um momento antes de escolher com o esquerdo.
4. Termine a sessão e abra **Editar capturas**. Desmarque os passos desnecessários, recorte as capturas e oculte os dados sensíveis. Escolha **Criar cópia ordenada** para manter o original.

[![ClickBadge](pt-PT-Interface.png)](Guide-pt-PT.md)

**Só o separador ativo** permite isolar o conteúdo em aplicações compatíveis. **Área do ecrã** grava tudo o que estiver visível no retângulo, incluindo notificações e partes de outras janelas. Citrix, RDP e outras aplicações podem limitar a captura. Consulte o [guia ilustrado](Guide-pt-PT.md#sources).

## Anotações de texto

Em Editar capturas, ative uma linha a manter e escolha «Texto…». Introduza uma linha, escolha o tipo de letra, o tamanho e as cores e arraste o texto. Pode incluir contorno, fundo transparente e seta. Clique no destino ou arraste a ponta da seta. Adicionar permite até 32 anotações por captura. Selecione uma anotação para a editar ou eliminar. Aplique e crie uma cópia ordenada. Só os PNG em Annotes mostram o texto. Guarde Annotations.txt com a sessão para poder editar as anotações. Este ficheiro contém os textos em claro. Use uma máscara para dados sensíveis. Se o recorte cortar o texto ou a ponta, mova-os ou aumente a moldura.

Abra as sessões com títulos no ClickBadge 1.45 ou posterior. Para editar anotações, use a versão 1.46 ou posterior com os mesmos tipos de letra. Se o resultado diferir do PNG guardado, a ordenação é bloqueada para proteger os retoques.

### Reutilizar um estilo de anotação

Em «Texto…», selecione uma anotação, ajuste o aspeto e clique em «Guardar como…». Dê um nome ao estilo, por exemplo «Sugestão», e clique em «Criar». Noutra sessão, selecione a anotação e escolha «Sugestão» na lista «Estilo». Verifique o enquadramento e clique em «Aplicar». O estilo inclui o tipo de letra, o tamanho, as cores do texto e do fundo, a transparência, o contorno e a opção de seta. A anotação mantém o texto e as posições. «Definições iniciais» repõe o aspeto original. Em «Gerir», pode atualizar, mudar o nome ou eliminar um estilo. As alterações são imediatas e preservam as sessões guardadas. Os estilos ficam no ficheiro local styles-textes.txt da sua conta do Windows.

### Exportar estilos de texto

Em «Texto…», selecione «Gerir → Exportar estilos…». Assinale os estilos guardados que pretende partilhar, verifique a pré-visualização e clique em «Exportar…». Escolha um nome novo para o ficheiro `.cbtextstyles`. O ficheiro contém apenas os nomes e a formatação dos estilos selecionados em texto simples. Verifique os nomes antes de o partilhar. As legendas, as posições, as capturas e os perfis OCR permanecem no seu computador. [Partilhar estilos de texto](Guide-pt-PT.md#text-styles)

### Importar estilos de texto

No ClickBadge 1.48.0 ou posterior, selecione «Texto… → Gerir → Importar estilos…» e abra o ficheiro `.cbtextstyles`. Assinale os estilos a importar. Os estilos idênticos com o mesmo nome são ignorados. Se a formatação for diferente, compare as pré-visualizações e escolha «Criar cópia» (opção inicial), «Manter» ou «Substituir». «Todos os conflitos» permite escolher uma ação comum e ajustá-la em cada linha. Ao confirmar, os estilos são guardados de imediato na biblioteca. Para aplicar um estilo a uma legenda, selecione-o na lista «Estilo».

### Escolher a ação predefinida para os estilos de texto

Em «Definições → Ações predefinidas em caso de conflito na importação», selecione «Criar cópia», «Manter» ou «Substituir» em «Estilos de anotações de texto». A opção é guardada de imediato na sua conta do Windows e é independente dos estilos de marcas. Aplica-se aos estilos com o mesmo nome e formatação diferente. Por predefinição, o ClickBadge propõe uma cópia numerada ou mantém uma cópia idêntica já existente. Pode ajustar cada linha antes de confirmar a importação sem alterar a sua preferência.

### Anular uma ou várias importações de estilos de texto

Abra «Texto… → Gerir → Histórico…». Em «Importações a anular», mantenha «Última importação» ou escolha várias importações consecutivas a partir da mais recente. A data e o nome do primeiro estilo identificam a importação mais antiga da seleção. Verifique o resultado conjunto e confirme, por exemplo, com «Anular 3 importações». «Voltar» fecha a pré-visualização sem alterações. Os estilos substituídos são restaurados e os adicionados, incluindo as cópias, são eliminados. As legendas existentes mantêm a formatação. O histórico conserva as últimas 20 importações que alteraram a biblioteca, mesmo após reiniciar. Se editar, mudar o nome ou eliminar um estilo, as importações que dependem dele são removidas do histórico. As restantes continuam disponíveis.

## Título da captura

Em Editar capturas, selecione com Ctrl ou Shift as linhas a manter e clique em «Título…». Introduza até 200 caracteres e clique em Aplicar. O título mantém-se ao ordenar e recortar. A cópia ordenada guarda a coluna Titre em Etapes.csv e o metadado Title nos dois PNG, sem escrever na imagem. Para partilhar uma cópia sem títulos, marque a opção de remoção em «Título…». Também remove os campos de texto, EXIF e data dos PNG. Verifique separadamente o conteúdo visível e os restantes ficheiros. As sessões sem títulos usam sete colunas.

## **Idioma da aplicação**

Abra **Definições** → **Idioma da aplicação** antes ou depois de gravar. Na interface francesa escolha **Paramètres → Langue de l’application → Português (Portugal)**. Ao mudar de idioma a janela volta a abrir. Repita a pré-visualização.

O modo Windows reconhece variantes regionais de francês, inglês, espanhol, alemão e português. Os outros idiomas usam inglês dos EUA. As contas com definições anteriores sem preferência de idioma mantêm o francês. A escolha fica guardada por conta em `language.txt`.

**Français** (`fr-FR`) · **English (United States)** (`en-US`) · **Español (España)** (`es-ES`) · **Deutsch (Deutschland)** (`de-DE`) · **Português (Portugal)** (`pt-PT`)

## Idioma do OCR

**Definições → Idioma do OCR** · Escolha um idioma de OCR instalado no Windows. Pode manter a interface em português e ler capturas em inglês. A escolha fica guardada na sua conta e aplica-se à próxima análise sem reiniciar a aplicação. (`ocr-language.txt`)

**Automático** dá prioridade ao francês, depois ao inglês e por fim ao primeiro idioma disponível. Se o idioma escolhido deixar de estar disponível, o ClickBadge mantém a preferência e avisa que está a usar outro idioma. A janela de deteção e `-check` indicam o idioma utilizado. Sem motor de OCR, use máscaras manuais.

### Idioma do OCR por perfil

Abra **Perfis e regras OCR…** e selecione um perfil. Escolha um **Idioma do OCR** instalado no Windows e clique em **Guardar perfil**. Selecione **Definição geral** para seguir a configuração da aplicação, tal como nos perfis sem idioma associado.

O ClickBadge seleciona o perfil de cada captura antes de ler o texto. Por exemplo, pode combinar francês e inglês britânico na mesma sessão. Ao mudar de perfil, apenas as capturas cujo idioma de reconhecimento mudou são lidas de novo. Sem perfil, aplica-se a definição geral.

Se o idioma não estiver disponível, o ClickBadge avisa e usa a definição geral sem alterar o perfil. O idioma mantém-se ao mudar o nome, duplicar ou partilhar o perfil cifrado. A fusão conserva a escolha do perfil inicial. Para abrir perfis com um idioma explícito, use o ClickBadge 1.44.0 ou posterior.

## **Atalhos de teclado**

- **Alt + Q** para capturar a área (janela ou separador).
- **Alt + Z** para capturar a área (janela ou separador) e marcar a posição do ponteiro.
- **Alt + D** para suspender a captura durante a introdução de dados sensíveis. Prima de novo para retomar a captura.
- **Alt + F** para terminar a sessão.

Os atalhos funcionam com ou sem captura automática. Em **Definições** → **Atalhos** atribua Ctrl, Alt ou Alt Gr com uma letra. Numa área fixa têm prioridade em todas as aplicações.

## Dados locais e OCR

As definições e os perfis ficam em `%LOCALAPPDATA%\ClickBadge`. Se existir apenas `%LOCALAPPDATA%\CaptureGuide`, é usada essa pasta. Ao mover uma sessão mantenha os nomes `Originaux`, `Annotes` e `Etapes.csv`.

A escolha manual por captura tem prioridade sobre o site exato, a aplicação e o perfil predefinido.

**Reveja cada imagem antes de partilhar.** O OCR pode omitir dados. Proteja originais e cópias de segurança. As pesquisas literais podem conter dados sensíveis. Para partilhar um perfil .cgocrx envie a palavra-passe em separado. Os ficheiros .cbstyles incluem nomes e definições em texto simples.

## Linha de comandos

```bat
start "" /b /wait ".\ClickBadge.exe" -check
echo %ERRORLEVEL%
```

Use uma opção de cada vez. `-check` verifica os requisitos locais, `-version` mostra a versão e `-help` apresenta a ajuda. Códigos de saída: 0 êxito, 1 aviso, 2 requisito em falta, 3 comando inválido ou erro de diagnóstico.

## Compilação e testes

Feche o ClickBadge e execute estes comandos na raiz do projeto com o PowerShell 7.2 ou posterior. O compilador usa o .NET Framework e os metadados do Windows. As traduções estão incorporadas no executável. O programa e os guias funcionam offline. Consulte o [inventário de dependências](lambda-it-mu_Dependances_ClickBadge_v1.51.0.json).

```powershell
.\src\Compiler.cmd
if ($LASTEXITCODE) { throw $LASTEXITCODE }
.\src\Compiler.cmd test
if ($LASTEXITCODE) { throw $LASTEXITCODE }
.\tests\Verifier-Dependances.ps1
.\tests\Verifier-Langues.ps1
```

Execute `tests\SortTests.exe pt-PT` para testar a edição, `tests\SortTests.exe pt-PT ocr` para o OCR e `tests\SortTests.exe language` para o seletor. Use o caminho completo do executável a partir de uma pasta temporária vazia diferente em cada teste. Para gerar o guia Markdown a partir do HTML use `.\tools\Generer-Guide.ps1 -Langue pt-PT`.

## Licença e comunicações

© 2026 lambda-it-mu · [GNU GPL v3](LICENSE)

Pode criar um fork e [comunicar erros](https://github.com/lambda-it-mu/ClickBadge/issues/new/choose) com dados fictícios. O repositório oficial não aceita contribuições externas. Comunique [vulnerabilidades em privado](https://github.com/lambda-it-mu/ClickBadge/security/advisories/new).
