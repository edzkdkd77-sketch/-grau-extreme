# Câmbio e grau em baixa velocidade

O protótipo agora prevê um câmbio manual arcade de cinco marchas e resposta de empinar ajustada por marcha.

## Comportamento desejado
- Botões de subir e reduzir marcha no HUD.
- Marchas baixas têm mais força de tração e facilitam levantar a frente.
- Marchas altas priorizam velocidade e exigem mais embalo para iniciar o grau.
- O botão de empinar funciona em baixa velocidade, a partir de um limite configurável.
- Para manter a manobra, o jogador precisa continuar acelerando e segurando o botão.
- Frear ou soltar o acelerador cancela a assistência de empinar.

## Sensação de peso
A moto não muda sua massa física real a cada troca de marcha. O controlador altera a resposta de torque e a transferência de peso simulada, fazendo a frente parecer mais leve nas marchas baixas. Isso é mais estável do que alterar Rigidbody.mass durante a pilotagem.

## Conectar os botões
Crie dois botões no Canvas:
- Marcha +: MotorcycleHoldButton, ação GearUp.
- Marcha -: MotorcycleHoldButton, ação GearDown.

O botão de empinar continua usando a ação Wheelie.

## Ajustes
Os valores de gearPull, gearSpeedLimitKmh, minimumWheelieSpeedKmh e lowGearLiftBonus são parâmetros iniciais. Devem ser calibrados no Unity com testes de aceleração, estabilidade, colisão e retorno da roda dianteira.

Ainda não foi feita validação dentro do Unity nem compilado um APK. A física atual é arcade e simplificada, não uma simulação completa de suspensão e contato das rodas.
