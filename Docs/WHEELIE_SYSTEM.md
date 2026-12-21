# Sistema de grau: direção de jogabilidade

O objetivo é chegar a uma sensação arcade de pilotagem próxima à experiência de jogos do gênero, incluindo Projeto Grau, mas com implementação e código próprios. Não copiamos código, interface, mapas ou modelos protegidos de outro jogo.

## Comportamento desejado
- O jogador segura o botão de empinar para iniciar a manobra.
- A manobra só começa quando a moto atinge uma velocidade mínima.
- A frente sobe progressivamente, sem saltar instantaneamente para o ângulo máximo.
- Enquanto segura o botão, o controlador tenta manter um ângulo-alvo.
- Soltar o botão faz a frente descer suavemente.
- Frear cancela a assistência de empinar.
- Direção continua funcionando durante a manobra, com inclinação reduzida.
- O comportamento deve ser ajustável por moto.

## Parâmetros atuais
No componente MotorcycleController:
- Minimum Wheelie Speed Kmh: velocidade mínima para iniciar.
- Target Wheelie Angle: ângulo-alvo da manobra.
- Wheelie Torque Gain: força de correção para alcançar o ângulo.
- Wheelie Damping: reduz oscilações.
- Balance Assist: ajuda a recuperar a posição vertical.
- Front Down Torque: limita o ângulo e ajuda a baixar a frente.

## Conectar o botão touch
1. Crie um botão no Canvas chamado Empinar.
2. Adicione MotorcycleHoldButton ao botão.
3. Arraste a moto para o campo Motorcycle.
4. Escolha Wheelie em Control Action.
5. O componente recebe PointerDown para iniciar e PointerUp/PointerExit para soltar.

## Importante para a próxima iteração
Esta versão usa um Rigidbody simplificado e assistência de torque. Ainda não simula separadamente a suspensão e o contato de cada roda. Para uma sensação mais convincente, a próxima fase deve incluir rodas físicas, suspensão dianteira/traseira, aderência, transferência de peso e ajustes por categoria de moto.

Os números atuais são valores iniciais de protótipo e precisam ser calibrados dentro do Unity em testes reais. Ainda não foi gerado nem validado um APK.
