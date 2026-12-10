[English](../en/DAILY-USE.md) · [Dansk](../da/DAILY-USE.md) · [Deutsch](../de/DAILY-USE.md) · [Todos os idiomas do guia](USER-GUIDES.md)

# Uso diário

[Visão geral do produto](https://camera-control-studio.briankristensen.dk/?lang=pt)

**[Veja a câmera sem iniciar uma reunião](#pr%C3%A9via-da-c%C3%A2mera)**

![Guia rápido para mover a câmera, ajustar o zoom, ativar uma posição salva, arrastar com o botão central e abrir o guia completo. Uma indicação amarela aponta para o olho na parte inferior, que abre a prévia da câmera.](../images/quick-guide/pt.png)

*Guia escrito para Camera Control Studio 1.1.5.*

![Camera Control Studio mostra o botão central como joystick e como as posições salvas mudam o enquadramento em uma videochamada](../images/app-zoom-banner.png)

[Solução de problemas](TROUBLESHOOTING.md)

Use o Camera Control Studio para mover a câmera e ajustar o zoom. Use seu aplicativo de vídeo para ver ou gravar a imagem. Uma **predefinição** salva um enquadramento. Um **perfil** reúne a câmera e os ajustes de uma configuração.

**Predefinições para transmissões ao vivo**

Salve os enquadramentos que vai usar antes de entrar ao vivo. Comece com um plano aberto do palco, um close do palestrante e um plano da mesa de café. Dê nomes fáceis de achar às predefinições.

Quando a conversa mudar de lugar, clique em **▶** ao lado do próximo enquadramento. A câmera vai para a posição salva. Acompanhe a imagem no aplicativo de transmissão enquanto a câmera se move.

![Setas ligam seis predefinições aos seus enquadramentos, entre eles o palco inteiro, o palestrante e a mesa de café.](../images/preset-app-example-4k/preset-app-example-pt.png)

Abra o aplicativo de vídeo e escolha a câmera. Abra o Camera Control Studio e escolha um perfil na parte de baixo. Clique duas vezes no botão da câmera na roda de controle e escolha a mesma câmera. Confira a imagem no aplicativo de vídeo ao mover a câmera.

![Roda de direção e controle deslizante de zoom ao lado da lista predefinida · Prévia da câmera](../images/screenshots/1.1.5/pt/main.png)

## Sumário

- [Geral](#geral)
- [Prévia da câmera](#pr%C3%A9via-da-c%C3%A2mera)
- [1. Ative uma predefinição](#1-ative-uma-predefinição)
- [2. Ajuste o enquadramento](#2-ajuste-o-enquadramento)
- [3. Salve uma predefinição temporária](#3-salve-uma-predefinição-temporária)
- [4. Sair](#4-sair)
- [5. Relatar problemas](#5-relatar-problemas)
- [Caixa de diálogo de erro](#caixa-de-diálogo-de-erro)

## Geral

Clique em **?** para obter ajuda. Passe o mouse sobre um botão para ver seu nome e ação. Uma direção é bloqueada no último limite que a câmera pode alcançar. [Como funciona o FOV automático](SETUP.md#defina-o-campo-de-vis%C3%A3o)

## Prévia da câmera

Clique no olho na parte inferior da janela principal e escolha **Sim**. A imagem ao vivo abre em uma janela separada. Feche-a antes de usar a câmera em uma reunião ou transmissão. A prévia pode interferir nos aplicativos de reunião ou transmissão que usam esta câmera.

[Conexão e compatibilidade](TROUBLESHOOTING.md#pr%C3%A9via-da-c%C3%A2mera) · [Teste sua câmera](HARDWARE-TEST.md)

## 1. Ative uma predefinição

Clique em ▶ em uma linha na lista de predefinições ou clique duas vezes no nome.
Você também pode selecionar a linha e pressionar Enter.

| Cor | Significado |
| --- | --- |
| Amarelo | O aplicativo está movendo a câmera em direção à predefinição. |
| Verde | O driver da câmera informa que as coordenadas salvas foram alcançadas. |
| Azul | A predefinição não está marcada como ativa. |

Verde significa que o driver informa a posição salva e FOV, se salva. Verifique a imagem em seu stream. Se o piloto não conseguir confirmar o tiro a tempo, a linha fica azul. Leia a mensagem de status para ver o que aconteceu.

### Atalhos para posições

Em **Configurações → Predefinições**, escolha **Adicionar predefinição permanente** ou **Editar predefinição**. Defina um **Atalho de teclado**, como Ctrl+Shift+1, e salve. O atalho recupera a posição enquanto o Camera Control Studio estiver aberto, mesmo que outro aplicativo esteja em foco. Ele vale para a câmera e o perfil ativos.

O editor avisa se o atalho já estiver atribuído ou se o Windows não conseguir registrá-lo. Escolha outra combinação. Para remover o atalho, selecione **Sem atalho** e salve.

![Editor de posição com Ctrl, Shift e a tecla 1 selecionados](../images/screenshots/1.1.5/pt/preset-editor.png)

## 2. Ajuste o enquadramento

### Panela

Use as setas internas para movimentos normais e as externas para movimentos maiores. As setas diagonais movem a câmera para o lado e para cima ou para baixo ao mesmo tempo. Mantenha uma seta pressionada para continuar. Solte para parar.

![Roda de direção com dois anéis de setas e o botão da câmera no centro](../images/screenshots/1.1.5/pt/main.png)

### Botão da câmera no centro da roda

- **Clique duas vezes para escolher uma câmera.** A lista de câmeras é aberta.
- **Segure e arraste.** Comece no ícone da câmera. Arraste para os lados para deslocar ou para cima e para baixo para inclinar. Arraste um pouco para movimentos lentos ou mais para movimentos mais rápidos, até o dobro da velocidade rápida. Solte o botão ou mova o ponteiro de volta para onde você começou a parar.

Em **Configurações → Panorâmica**, você pode desativar o arrasto ou alternar para um único clique para seleção da câmera. Ambas as opções são salvas no perfil ativo.

### Zoom

Use os botões da lupa para ampliar. Mantenha um botão pressionado para repetir a ação.
Arraste o controle deslizante para ajustar o zoom conforme você o move.

### Restaurar quadro completo

Clique no botão quadrado com o ícone de moldura abaixo do botão de diminuir o zoom. A câmera diminui o zoom o máximo que pode e seleciona seu campo de visão mais amplo, se suportar essa configuração. Isso altera a imagem da câmera. A janela do aplicativo mantém seu tamanho.

### Pare de panoramizar

Pressione Esc para interromper uma panorâmica em andamento.

> Pan, tilt ou zoom manual cancela o movimento para a predefinição e limpa a cor ativa.

### Teclas de seta e roda do mouse

Ative **Controlar a câmera com as setas e a roda do mouse** em **Configurações → Panorâmica**. A opção vem desativada. Os controles funcionam somente quando a janela principal está em foco.

Use as setas para girar ou inclinar a câmera em passos normais. Segure Shift para passos rápidos ou Ctrl para passos pequenos. Role sobre os controles da câmera para ajustar o zoom. Solte a seta ou pressione Esc para parar.

![Opção de controle com setas e roda do mouse desativada](../images/screenshots/1.1.5/pt/settings.png)

## 3. Salve uma predefinição temporária

Clique em **+** acima da lista predefinida, insira um nome e salve. A posição atual aparece abaixo das predefinições permanentes.
As predefinições temporárias não têm ícone. Eles duram até você fechar o aplicativo e são mantidos separadamente para cada perfil e câmera.

Selecione uma linha temporária e clique em **×** acima da lista predefinida para removê-la. Todas as predefinições temporárias são removidas quando o aplicativo é fechado.
Para usar uma posição posteriormente, crie-a em **Configurações → Predefinições**. Você não pode editar ou excluir predefinições permanentes na lista principal.

## 4. Sair

Se um controle falhar, leia a mensagem na área de status na parte inferior. A câmera pode não suportar o recurso ou pode estar indisponível.

Feche o aplicativo normalmente. O aplicativo lembra o perfil ativo e o layout da janela.

## 5. Relatar problemas

Relate problemas ou solicite recursos em **Contato e sobre → Contato**.

Consulte [Setup](SETUP.md) para direção da câmera, predefinições permanentes, configurações de imagem, perfis e etapas de movimento.

## Caixa de diálogo de erro

Se um erro inesperado interromper uma ação, feche a caixa e tente de novo. Se a mensagem indicar que o aplicativo será fechado, abra-o novamente.

![Caixa de diálogo de erro com botões para relatar o erro, localizar o log e fechar](../images/screenshots/1.1.5/pt/error-dialog.png)

**Mostrar arquivo de log** seleciona o registro de diagnóstico no Explorador de Arquivos, quando disponível. **Relatar no GitHub** oferece a opção de salvar um ZIP de suporte e depois abre o modelo de relatório de erro no GitHub. O ZIP pode incluir uma captura da caixa de diálogo, logs, configurações de perfil e janela e um relatório do sistema. Revise o ZIP e anexe-o ao rascunho.
