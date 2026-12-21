# Câmbio, embreagem e grau

O protótipo inclui câmbio manual arcade de cinco marchas, botão de grau e uma embreagem com resposta de arrancada.

## Comportamento da embreagem
- Segurar a embreagem desacopla a tração da roda traseira.
- Com a embreagem pressionada e o acelerador acionado, o motor sobe de giro.
- Soltar a embreagem com o acelerador pressionado dispara um pulso curto de força e torque, ajudando a levantar a dianteira.
- Tocar e soltar repetidamente a embreagem enquanto acelera produz pulsos separados, criando a sensação de pequenas quicadas.
- Frear cancela o pulso de arrancada.

## Controles
Adicione ao Canvas um botão de embreagem usando `MotorcycleHoldButton` com a ação `Clutch`. O botão deve chamar `SetClutch(true)` ao pressionar e `SetClutch(false)` ao soltar. Os botões de acelerar, frear, direção, grau e troca de marcha continuam separados.

## Câmbio e sensação
- Marchas baixas entregam mais força e facilitam levantar a frente.
- Marchas altas priorizam velocidade.
- A massa física não muda entre marchas; a resposta de torque é ajustada para transmitir a sensação de frente mais leve nas marchas baixas.

## Calibração pendente
Os valores de RPM, força e torque da embreagem são parâmetros iniciais. A sensação final depende de calibrar no Unity com o Rigidbody, colisões e geometria da moto. Esta é uma simulação arcade, não reprodução exata da física ou dos sistemas internos de outro jogo.

**Importante:** os scripts ainda não foram compilados nem testados no Unity, e não há APK validado.
