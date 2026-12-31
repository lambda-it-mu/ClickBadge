# <img src="ClickBadge.svg" width="48" height="48" align="middle" alt=""> ClickBadge — Guia do utilizador

WINDOWS 64-BIT / VERSÃO 1.51.0

Documente um procedimento, assinale os cliques e oculte os dados sensíveis antes de partilhar as capturas.

Extraia o ZIP e abra [Guide-pt-PT.html](Guide-pt-PT.html) para consultar o guia offline ou [Essai-pt-PT.html](Essai-pt-PT.html) para praticar.

[Français](Guide.md) · [English (United States)](Guide-en-US.md) · [Español (España)](Guide-es-ES.md) · [Deutsch (Deutschland)](Guide-de-DE.md) · [Primeira captura](#first) · [Modos de captura](#sources) · [Idioma e definições](#settings) · [Atalhos de teclado](#keys) · [Ordenar e recortar](#edit) · [Partilhar estilos de texto](#text-styles) · [Marcas e cores](#markers) · [Partilhar estilos e anular importações](#styles) · [Ocultar ou substituir dados](#mask) · [Reconhecimento local de texto](#ocr) · [Perfis e regras OCR](#profiles) · [Sites, aplicações e capturas](#links) · [Partilhar perfis protegidos](#share) · [Guardar e verificar](#files) · [Linha de comandos e ajuda](#cli)

<a name="first"></a>

## Primeira captura

No Windows 11 x64 com .NET Framework 4.8 ou posterior, extraia todo o ZIP para uma pasta local com permissão de escrita. Mantenha juntos o executável, as páginas HTML e as imagens.

Abra [a página de treino](Essai-pt-PT.html) no navegador e execute ClickBadge.exe. Escolha a janela do navegador e **Janela inteira**. Para mudar do francês, abra Paramètres → Langue de l’application → Português (Portugal).

### Pré-visualizar

Escolha o destino em **Pasta** e clique em **Pré-visualizar**. Verifique as margens. Não inicie se a imagem estiver preta ou errada. Ative **Capturar cliques esquerdo e direito** e **Adicionar o resultado após 1 segundo**. Clique em **Iniciar**, volte ao navegador e clique duas vezes no botão da página com dois segundos de intervalo. Termine com Alt + F e abra a pasta com **Abrir**.

[![Pré-visualizar](pt-PT-Interface.png)](pt-PT-Interface.png)

_Pré-visualizar · Ampliar imagem_

> Pratique com dados fictícios. Suspenda antes de introduzir dados confidenciais e retome apenas quando já não estiverem visíveis. Proteja os originais, as cópias de segurança e os perfis.

<a name="sources"></a>

## Modos de captura

### Janela inteira

Inclui as barras da janela escolhida. Para Citrix ou RDP escolha a janela restaurada do cliente local. Algumas sessões impedem a captura.

### Só o separador ativo

Mantenha o separador ativo no navegador, Notepad++, Windows Terminal ou Explorador de Ficheiros do Windows 11. Neste último só é captada a lista de ficheiros. Se mudar de separador, volte ao inicial e retome. Após redimensionar a janela aguarde pelo ajuste do enquadramento e, se necessário, repita a última ação.

### Área do ecrã

Clique em **Delimitar** e arraste o rato. Esc cancela. Verifique a pré-visualização. É captado tudo o que estiver visível dentro do retângulo fixo, incluindo notificações e partes de janelas. Se mudar a disposição dos ecrãs, pare e volte a selecionar a área.

[![Área do ecrã](pt-PT-Zone-ecran.png)](pt-PT-Zone-ecran.png)

_Área do ecrã · Ampliar imagem_

### Clique direito

Abra o menu de contexto com o botão direito, aguarde um instante e escolha uma opção com o esquerdo. Se faltar o menu, use **Área do ecrã**.

<a name="settings"></a>

## Idioma e definições

### Idioma da aplicação

Antes ou depois da gravação abra **Definições** → **Idioma da aplicação**. Escolha um idioma ou **Usar o idioma do Windows**. A janela volta a abrir e a escolha fica guardada para a sua conta. Repita a pré-visualização.

[![Idioma da aplicação](pt-PT-Parametres.png)](pt-PT-Parametres.png)

_Idioma da aplicação · Ampliar imagem_

### Idioma do OCR

**Definições → Idioma do OCR** · Escolha um idioma de OCR instalado no Windows. Pode manter a interface em português e ler capturas em inglês. A escolha fica guardada na sua conta e aplica-se à próxima análise sem reiniciar a aplicação.

**Automático** dá prioridade ao francês, depois ao inglês e por fim ao primeiro idioma disponível. Se o idioma escolhido deixar de estar disponível, o ClickBadge mantém a preferência e avisa que está a usar outro idioma. A janela de deteção e `-check` indicam o idioma utilizado. Sem motor de OCR, use máscaras manuais.

Na primeira utilização aplica-se o idioma do Windows. As variantes de francês, inglês, espanhol, alemão e português usam fr-FR, en-US, es-ES, de-DE e pt-PT. Para os restantes idiomas usa-se en-US. Se já houver definições sem escolha de idioma, mantém-se o francês. O OCR, os dados e os nomes dos ficheiros não mudam. As caixas de diálogo do Windows podem seguir o idioma do sistema.

### Aspeto

Escolha Windows, **Claro** ou **Escuro**. O contorno azul indica a escolha. O tema do Windows não muda.

[![Aspeto](pt-PT-Parametres-clairs.png)](pt-PT-Parametres-clairs.png)

_Aspeto · Ampliar imagem_

### Nova captura

Volte a **Nova captura**. Clique em **Atualizar** se a janela que abriu não aparecer na lista.

[![Nova captura](pt-PT-Interface-claire.png)](pt-PT-Interface-claire.png)

_Nova captura · Ampliar imagem_

### Janela compacta

[![Janela compacta](pt-PT-Interface-compacte.png)](pt-PT-Interface-compacte.png)

_Janela compacta · Ampliar imagem_

Reduza a largura para ver apenas os ícones laterais. Passe o ponteiro sobre eles para identificar as ações.

### Janela ampliada

[![Janela ampliada](pt-PT-Interface-agrandie.png)](pt-PT-Interface-agrandie.png)

_Janela ampliada · Ampliar imagem_

Aumente a janela para ver mais detalhes. A aplicação memoriza o tamanho e a posição de cada janela, mesmo com vários ecrãs.

### Tamanho e posição

Em **Definições** clique em **Repor** e confirme. A janela principal fica centrada e as 20 secundárias retomam os valores iniciais ao abrir. Mantêm-se o tema, as capturas e os perfis.

[![Tamanho e posição](pt-PT-Reinitialisation.png)](pt-PT-Reinitialisation.png)

_Tamanho e posição · Ampliar imagem_

<a name="keys"></a>

## Atalhos de teclado

| Teclas | Ação | Utilização |
| --- | --- | --- |
| <kbd>Alt + Q</kbd> | Captura manual | para capturar a área (janela ou separador). |
| <kbd>Alt + Z</kbd> | Captura com marca | para capturar a área (janela ou separador) e marcar a posição do ponteiro. |
| <kbd>Alt + D</kbd> | Pausa / retomar | para suspender a captura durante a introdução de dados sensíveis. Prima de novo para retomar a captura. |
| <kbd>Alt + F</kbd> | Parar | para terminar a sessão. |

Os atalhos de janela e separador também funcionam na área fixa do ecrã. Passe o ponteiro sobre os atalhos para ver a ajuda.

### Atalhos de teclado

Os atalhos funcionam com ou sem captura automática. Mantenha a janela de destino em primeiro plano. Numa área fixa os atalhos aplicam-se a todas as aplicações. Em **Definições** → **Atalhos**, escolha a ação e prima Ctrl, Alt ou Alt Gr com uma letra de A a Z. Clique em **Guardar**. Em caso de conflito, mude a combinação.

[![Atalhos de teclado](pt-PT-Raccourcis.png)](pt-PT-Raccourcis.png)

_Atalhos de teclado · Ampliar imagem_

<a name="edit"></a>

## Ordenar e recortar

### Editar capturas

Abra a pasta com Etapes.csv. Desmarque **Manter** ou prima Delete para excluir uma linha. **Remover resultados** remove as imagens de resultado. Compare **Antes** e **Depois** antes de guardar.

[![Editar capturas](pt-PT-Tri.png)](pt-PT-Tri.png)

_Editar capturas · Ampliar imagem_

### Recortar

Desenhe a área a manter ou ajuste as margens em píxeis. Escolha **Esta captura** ou **Toda a sessão**. Use margens proporcionais se as imagens tiverem tamanhos diferentes.

[![Recortar](pt-PT-Recadrage.png)](pt-PT-Recadrage.png)

_Recortar · Ampliar imagem_

### Pré-visualização

Verifique se o centro do clique continua visível. Corrija as linhas com «!» individualmente ou clique em **Anular recortes**. Ao guardar, as coordenadas são ajustadas.

[![Pré-visualização](pt-PT-Apercu-recadrage.png)](pt-PT-Apercu-recadrage.png)

_Pré-visualização · Ampliar imagem_

### Título da captura

Em Editar capturas, selecione com Ctrl ou Shift as linhas a manter e clique em «Título…». Introduza até 200 caracteres e clique em Aplicar. O título mantém-se ao ordenar e recortar. A cópia ordenada guarda a coluna Titre em Etapes.csv e o metadado Title nos dois PNG, sem escrever na imagem. Para partilhar uma cópia sem títulos, marque a opção de remoção em «Título…». Também remove os campos de texto, EXIF e data dos PNG. Verifique separadamente o conteúdo visível e os restantes ficheiros. As sessões sem títulos usam sete colunas.

[![Título da captura](pt-PT-Titre.png)](pt-PT-Titre.png)

_Título da captura_

### Anotações de texto

Em Editar capturas, ative uma linha a manter e escolha «Texto…». Introduza uma linha, escolha o tipo de letra, o tamanho e as cores e arraste o texto. Pode incluir contorno, fundo transparente e seta. Clique no destino ou arraste a ponta da seta. Adicionar permite até 32 anotações por captura. Selecione uma anotação para a editar ou eliminar. Aplique e crie uma cópia ordenada. Só os PNG em Annotes mostram o texto. Guarde Annotations.txt com a sessão para poder editar as anotações. Este ficheiro contém os textos em claro. Use uma máscara para dados sensíveis. Se o recorte cortar o texto ou a ponta, mova-os ou aumente a moldura.

Abra as sessões com títulos no ClickBadge 1.45 ou posterior. Para editar anotações, use a versão 1.46 ou posterior com os mesmos tipos de letra. Se o resultado diferir do PNG guardado, a ordenação é bloqueada para proteger os retoques.

[![Anotações de texto](pt-PT-Texte.png)](pt-PT-Texte.png)

_Anotações de texto_

### Reutilizar um estilo de anotação

Em «Texto…», selecione uma anotação, ajuste o aspeto e clique em «Guardar como…». Dê um nome ao estilo, por exemplo «Sugestão», e clique em «Criar». Noutra sessão, selecione a anotação e escolha «Sugestão» na lista «Estilo». Verifique o enquadramento e clique em «Aplicar». O estilo inclui o tipo de letra, o tamanho, as cores do texto e do fundo, a transparência, o contorno e a opção de seta. A anotação mantém o texto e as posições. «Definições iniciais» repõe o aspeto original. Em «Gerir», pode atualizar, mudar o nome ou eliminar um estilo. As alterações são imediatas e preservam as sessões guardadas. Os estilos ficam no ficheiro local styles-textes.txt da sua conta do Windows.

[![Reutilizar um estilo de anotação](pt-PT-Style-texte.png)](pt-PT-Style-texte.png)

_Reutilizar um estilo de anotação_

<a name="text-styles"></a>

### Exportar estilos de texto

Em «Texto…», selecione «Gerir → Exportar estilos…». Assinale os estilos guardados que pretende partilhar, verifique a pré-visualização e clique em «Exportar…». Escolha um nome novo para o ficheiro `.cbtextstyles`. O ficheiro contém apenas os nomes e a formatação dos estilos selecionados em texto simples. Verifique os nomes antes de o partilhar. As legendas, as posições, as capturas e os perfis OCR permanecem no seu computador.

[![Exportar estilos de texto](pt-PT-Partage-texte.png)](pt-PT-Partage-texte.png)

_Exportar estilos de texto_

### Importar estilos de texto

No ClickBadge 1.48.0 ou posterior, selecione «Texto… → Gerir → Importar estilos…» e abra o ficheiro `.cbtextstyles`. Assinale os estilos a importar. Os estilos idênticos com o mesmo nome são ignorados. Se a formatação for diferente, compare as pré-visualizações e escolha «Criar cópia» (opção inicial), «Manter» ou «Substituir». «Todos os conflitos» permite escolher uma ação comum e ajustá-la em cada linha. Ao confirmar, os estilos são guardados de imediato na biblioteca. Para aplicar um estilo a uma legenda, selecione-o na lista «Estilo».

[![Importar estilos de texto](pt-PT-Import-texte.png)](pt-PT-Import-texte.png)

_Importar estilos de texto_

<a name="text-default"></a>

### Escolher a ação predefinida para os estilos de texto

Em «Definições → Ações predefinidas em caso de conflito na importação», selecione «Criar cópia», «Manter» ou «Substituir» em «Estilos de anotações de texto». A opção é guardada de imediato na sua conta do Windows e é independente dos estilos de marcas. Aplica-se aos estilos com o mesmo nome e formatação diferente. Por predefinição, o ClickBadge propõe uma cópia numerada ou mantém uma cópia idêntica já existente. Pode ajustar cada linha antes de confirmar a importação sem alterar a sua preferência.

<a name="text-undo"></a>

### Anular uma ou várias importações de estilos de texto

Abra «Texto… → Gerir → Histórico…». Em «Importações a anular», mantenha «Última importação» ou escolha várias importações consecutivas a partir da mais recente. A data e o nome do primeiro estilo identificam a importação mais antiga da seleção. Verifique o resultado conjunto e confirme, por exemplo, com «Anular 3 importações». «Voltar» fecha a pré-visualização sem alterações. Os estilos substituídos são restaurados e os adicionados, incluindo as cópias, são eliminados. As legendas existentes mantêm a formatação. O histórico conserva as últimas 20 importações que alteraram a biblioteca, mesmo após reiniciar. Se editar, mudar o nome ou eliminar um estilo, as importações que dependem dele são removidas do histórico. As restantes continuam disponíveis.

[![Anular uma ou várias importações de estilos de texto](pt-PT-Annulation-texte.png)](pt-PT-Annulation-texte.png)

_Anular uma ou várias importações de estilos de texto_

<a name="markers"></a>

## Marcas e cores

### Anotações e máscaras

Abra **Definições** → **Anotações e máscaras**. Escolha as cores do círculo, do fundo, do número e da máscara. **Contraste automático** escolhe branco ou preto para o número. Guarde os valores para as próximas capturas.

[![Anotações e máscaras](pt-PT-Annotations.png)](pt-PT-Annotations.png)

_Anotações e máscaras · Ampliar imagem_

### Marcas

Selecione os números com Ctrl ou Shift e clique em **Marcas**. As linhas selecionadas e as caixas **Manter** têm funções distintas.

[![Marcas](pt-PT-Reperes-selection.png)](pt-PT-Reperes-selection.png)

_Marcas · Ampliar imagem_

### Personalizar marcas

Aplique o estilo à seleção ou à sessão. O símbolo ◆ indica um estilo individual. Clique em **Usar estilo da sessão** para voltar ao estilo comum.

[![Personalizar marcas](pt-PT-Reperes.png)](pt-PT-Reperes.png)

_Personalizar marcas · Ampliar imagem_

### Guardar como

Dê um nome ao estilo e clique em **Criar**. As cores, o contraste, a espessura e o tamanho do emblema ficam guardados. A máscara é independente.

[![Guardar como](pt-PT-Style-repere.png)](pt-PT-Style-repere.png)

_Guardar como · Ampliar imagem_

<a name="styles"></a>

## Partilhar estilos e anular importações

### Exportar estilos

Em **Gerir ▾** escolha **Exportar estilos**. Assinale os estilos e clique em **Exportar**. O ficheiro .cbstyles contém nomes e definições em texto simples. Verifique os nomes antes de partilhar.

[![Exportar estilos](pt-PT-Styles-export.png)](pt-PT-Styles-export.png)

_Exportar estilos · Ampliar imagem_

### Importar estilos

Abra o ficheiro recebido e compare os estilos. Os duplicados idênticos são ignorados.

[![Importar estilos](pt-PT-Styles-import.png)](pt-PT-Styles-import.png)

_Importar estilos · Ampliar imagem_

### Ação em caso de conflito

Para cada nome em conflito escolha **Manter**, **Substituir** ou **Criar cópia**. Pode aplicar uma opção a todos e depois ajustar linhas individuais. Em **Definições** → **Ações predefinidas em caso de conflito na importação → Estilos de marcas** defina a opção inicial. Verifique o número de substituições antes de confirmar.

[![Ação em caso de conflito](pt-PT-Styles-conflits.png)](pt-PT-Styles-conflits.png)

_Ação em caso de conflito · Ampliar imagem_

### Histórico

Abra o histórico e escolha quantas importações recentes quer anular, até 20. Verifique os estilos a restaurar ou eliminar. As sessões não mudam. Alterar um estilo pode impedir a anulação.

[![Histórico](pt-PT-Styles-annulation.png)](pt-PT-Styles-annulation.png)

_Histórico · Ampliar imagem_

<a name="mask"></a>

## Ocultar ou substituir dados

### Ocultar ou substituir

Selecione uma captura, clique em **Ocultar ou substituir** e desenhe um retângulo com margem. Deixe o texto vazio para criar uma máscara opaca. Escolha uma cor ou use **Conta-gotas**. Remova a área com o botão direito ou anule a última ação com Ctrl+Z.

[![Ocultar ou substituir](pt-PT-Masquage.png)](pt-PT-Masquage.png)

_Ocultar ou substituir · Ampliar imagem_

### Todas as máscaras

Use **Toda a sessão** apenas se os dados mantiverem a posição. Verifique cada imagem após deslocar a página e corrija as áreas desalinhadas.

[![Todas as máscaras](pt-PT-Apercu-masquage.png)](pt-PT-Apercu-masquage.png)

_Todas as máscaras · Ampliar imagem_

### Texto de substituição

Para substituir dados, escreva um valor fictício como 12345-jdoe e escolha um fundo. Cada retângulo pode conter um texto diferente.

[![Texto de substituição](pt-PT-Remplacement.png)](pt-PT-Remplacement.png)

_Texto de substituição · Ampliar imagem_

### Pré-visualização

Confirme que o novo texto é legível e que as margens não revelam carateres originais. Ajuste cada imagem antes de guardar.

[![Pré-visualização](pt-PT-Apercu-remplacement.png)](pt-PT-Apercu-remplacement.png)

_Pré-visualização · Ampliar imagem_

<a name="ocr"></a>

## Reconhecimento local de texto

> O detetor automático de números de telefone procura formatos franceses, independentemente do idioma da interface. Verifique outros formatos com pesquisas adicionais ou máscaras manuais.

### Deteção OCR

No editor clique em **Deteção OCR**. O OCR do Windows procura endereços de correio, IPv4, identificadores, possíveis códigos e telefones mesmo que mudem de posição. Adicione nomes ou referências separados por ponto e vírgula e clique em **Procurar**.

[![Deteção OCR](pt-PT-OCR.png)](pt-PT-OCR.png)

_Deteção OCR · Ampliar imagem_

**Distinguir maiúsculas** distingue maiúsculas de minúsculas. **Só palavras inteiras** exclui ocorrências dentro de palavras maiores. Ambas as opções estão desativadas por predefinição nas pesquisas adicionais. Repita a pesquisa após as alterar. Não afetam os detetores automáticos.

### Preparar substituições

Reveja as propostas. Edite o texto, esvazie a célula para ocultar ou desmarque a linha para a ignorar. Clique em **Preparar substituições** e verifique todas as pré-visualizações. Desenhe manualmente as áreas em falta.

[![Preparar substituições](pt-PT-Apercu-OCR.png)](pt-PT-Apercu-OCR.png)

_Preparar substituições · Ampliar imagem_

<a name="profiles"></a>

## Perfis e regras OCR

### Idioma do OCR por perfil

Abra **Perfis e regras OCR…** e selecione um perfil. Escolha um **Idioma do OCR** instalado no Windows e clique em **Guardar perfil**. Selecione **Definição geral** para seguir a configuração da aplicação, tal como nos perfis sem idioma associado.

O ClickBadge seleciona o perfil de cada captura antes de ler o texto. Por exemplo, pode combinar francês e inglês britânico na mesma sessão. Ao mudar de perfil, apenas as capturas cujo idioma de reconhecimento mudou são lidas de novo. Sem perfil, aplica-se a definição geral.

[![Idioma do OCR por perfil](pt-PT-Langue-profil.png)](pt-PT-Langue-profil.png)

_Idioma do OCR por perfil_

Se o idioma não estiver disponível, o ClickBadge avisa e usa a definição geral sem alterar o perfil. O idioma mantém-se ao mudar o nome, duplicar ou partilhar o perfil cifrado. A fusão conserva a escolha do perfil inicial. Para abrir perfis com um idioma explícito, use o ClickBadge 1.44.0 ou posterior.

### Novo perfil

Após a análise, assinale as linhas a manter e escolha **Novo perfil**. Use um nome sem dados sensíveis. O nome é visível, embora a conta do Windows proteja as regras.

[![Novo perfil](pt-PT-Profil-creation.png)](pt-PT-Profil-creation.png)

_Novo perfil · Ampliar imagem_

### Perfil OCR

Escolha um perfil após a análise para reutilizar substituições. **Atualizar** guarda as regras assinaladas, retira as desmarcadas e mantém as ausentes da sessão.

[![Perfil OCR](pt-PT-Profil-OCR.png)](pt-PT-Profil-OCR.png)

_Perfil OCR · Ampliar imagem_

### Predefinir

Em **Perfis e regras OCR** selecione o perfil e clique em **Predefinir**. Para deixar de o usar automaticamente sem o eliminar, clique em **Remover predefinição**.

[![Predefinir](pt-PT-Profil-defaut.png)](pt-PT-Profil-defaut.png)

_Predefinir · Ampliar imagem_

### Perfil predefinido

O perfil predefinido aplica-se se não houver uma associação mais específica. Verifique a escolha. Se o perfil estiver indisponível, escolha outro ou continue sem perfil.

[![Perfil predefinido](pt-PT-OCR-defaut.png)](pt-PT-OCR-defaut.png)

_Perfil predefinido · Ampliar imagem_

### Perfis e regras OCR

Também pode gerir perfis na janela principal sem gravar. Guarde ou anule as alterações pendentes antes de mudar de perfil. **Eliminar perfil** elimina o perfil local após confirmação.

[![Perfis e regras OCR](pt-PT-Gestion-profils.png)](pt-PT-Gestion-profils.png)

_Perfis e regras OCR · Ampliar imagem_

### Mudar nome

Escolha um nome livre. Mantêm-se as regras, a escolha predefinida e as associações manuais das capturas.

[![Mudar nome](pt-PT-Renommage-profil.png)](pt-PT-Renommage-profil.png)

_Mudar nome · Ampliar imagem_

### Duplicar

A cópia é independente e inclui as regras. Duplicar o perfil predefinido não altera a seleção automática.

[![Duplicar](pt-PT-Duplication-profil.png)](pt-PT-Duplication-profil.png)

_Duplicar · Ampliar imagem_

### Filtrar regras

Filtre por tipo ou substituição. **Origem exata** permite localizar o valor completo mesmo que só reste o seu resumo. Mostre as pesquisas personalizadas apenas num ambiente reservado.

[![Filtrar regras](pt-PT-Regles-OCR.png)](pt-PT-Regles-OCR.png)

_Filtrar regras · Ampliar imagem_

### Adicionar

Indique a origem e o texto fictício ou escolha **Máscara opaca**. Para texto livre use **Forçar pesquisa literal**. Confirme e clique em **Guardar perfil**. Quem receber o perfil poderá ler os termos literais.

[![Adicionar](pt-PT-Regle-ajout.png)](pt-PT-Regle-ajout.png)

_Adicionar · Ampliar imagem_

<a name="links"></a>

## Sites, aplicações e capturas

### Associações

Escolha **Site** ou **Aplicação**. Introduza o nome exato do site, por exemplo portal.example.org, ou o executável, por exemplo mstsc.exe. Escolha o perfil e clique em **Associar**.

[![Associações](pt-PT-Associations-OCR.png)](pt-PT-Associations-OCR.png)

_Associações · Ampliar imagem_

### Perfil automático

O site exato tem prioridade sobre a aplicação, seguido do perfil predefinido. Sem correspondência, a análise prossegue sem perfil. Numa área fixa não se identifica o site nem a aplicação.

[![Perfil automático](pt-PT-OCR-associe.png)](pt-PT-OCR-associe.png)

_Perfil automático · Ampliar imagem_

### Automático • por captura

Numa sessão com vários sites, compare o perfil e os números de captura em cada linha. O mesmo dado pode ter substituições diferentes consoante o perfil.

[![Automático • por captura](pt-PT-OCR-multisite.png)](pt-PT-OCR-multisite.png)

_Automático • por captura · Ampliar imagem_

### Perfis por captura

Selecione uma ou várias linhas. Aplique outro perfil, escolha **(Sem perfil)** ou clique em **Repor escolha automática**. Confirme, prepare as substituições e guarde a sessão ordenada. As associações gerais não mudam.

[![Perfis por captura](pt-PT-OCR-choix.png)](pt-PT-OCR-choix.png)

_Perfis por captura · Ampliar imagem_

<a name="share"></a>

## Partilhar perfis protegidos

### Exportar perfil

Abra **Partilhar perfil OCR** e escolha o perfil e um destino .cgocrx. Confirme uma palavra-passe única com pelo menos 15 carateres. Clique em **Exportar**. Envie o ficheiro e a palavra-passe por canais diferentes. Não são incluídas capturas.

[![Exportar perfil](pt-PT-Partage-export.png)](pt-PT-Partage-export.png)

_Exportar perfil · Ampliar imagem_

### Importar perfil

Abra apenas ficheiros de confiança. Escolha um nome local livre e introduza a palavra-passe recebida. Os perfis existentes não são substituídos.

[![Importar perfil](pt-PT-Partage-import.png)](pt-PT-Partage-import.png)

_Importar perfil · Ampliar imagem_

### Unir

Selecione o perfil base e outro perfil local ou um ficheiro protegido. Clique em **Comparar**. Ambos os originais serão mantidos.

[![Unir](pt-PT-Fusion-source.png)](pt-PT-Fusion-source.png)

_Unir · Ampliar imagem_

### Só conflitos

Reveja as diferenças. Escolha o valor local, o importado, outro texto ou uma máscara. Verifique as repetições a laranja, resolva os conflitos e clique em **Criar perfil combinado**.

[![Só conflitos](pt-PT-Fusion-OCR.png)](pt-PT-Fusion-OCR.png)

_Só conflitos · Ampliar imagem_

<a name="files"></a>

## Guardar e verificar

### Criar cópia ordenada

Escolha esta opção para manter a sessão original. É necessária se houver ficheiros adicionais. As imagens, as marcas e as linhas de Etapes.csv são renumeradas.

### Aplicar ordenação

Esta opção substitui a sessão depois de criar uma cópia de segurança completa numa pasta ao lado. Verifique as quantidades antes de confirmar.

> A ocultação e a substituição alteram definitivamente os píxeis dos PNG de saída em Originaux e Annotes. O original e a cópia de segurança podem conter dados sensíveis. Reveja cada imagem e partilhe apenas os ficheiros necessários.

<a name="cli"></a>

## Linha de comandos e ajuda

Na pasta extraída abra cmd.exe e execute os comandos em linhas separadas. Use uma opção de cada vez. Sem opções abre-se a janela principal.

`start "" /b /wait ".\ClickBadge.exe" -check`

`echo %ERRORLEVEL%`

| Opção | Ação |
| --- | --- |
| -check | Verificar os requisitos locais sem efetuar capturas. |
| -version | Mostrar a versão. |
| -help | Mostrar esta ajuda. |

| Código de saída | Resultado |
| --- | --- |
| 0 | Êxito |
| 1 | Aviso |
| 2 | Falta um requisito obrigatório |
| 3 | Comando inválido ou erro de diagnóstico |

O diagnóstico verifica 11 requisitos locais, incluindo o idioma do OCR selecionado. Se um atalho estiver ocupado, pare a sessão ou altere o atalho. Se faltarem imagens no guia, volte a extrair todo o ZIP.

Se a pré-visualização estiver preta, restaure a janela e verifique o controlador gráfico e as permissões. Respeite as restrições de captura. Se faltar o OCR, instale o reconhecimento ótico nas opções de idioma do Windows ou use áreas manuais.

### Licença GPL v3

Em **Definições** → **Acerca de** abra **Licença GPL v3** para ler a licença offline. Use dados fictícios nos relatórios de erros e o canal privado do GitHub para vulnerabilidades.

[![Licença GPL v3](pt-PT-Licence.png)](pt-PT-Licence.png)

_Licença GPL v3 · Ampliar imagem_

---

ClickBadge 1.51.0 · © 2026 lambda-it-mu · Windows 11 x64
