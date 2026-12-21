# Montagem do primeiro protótipo no Unity

> Estes scripts são a base inicial. Eles ainda precisam ser importados e testados em um projeto Unity real. Não representam um APK pronto.

## 1. Criar o projeto
1. No Unity Hub, crie um projeto 3D usando URP.
2. Salve o projeto e configure Android em Build Profiles (ou Build Settings, conforme a versão).
3. Crie as pastas `Assets/Scripts/Vehicle` e `Assets/Scripts/UI`.
4. Copie os scripts deste repositório para as pastas correspondentes.

## 2. Montar a moto provisória
1. Crie um objeto vazio chamado `Motorcycle`.
2. Adicione um modelo provisório (por exemplo, cápsulas e cilindros) como filhos visuais.
3. Adicione um Rigidbody ao objeto principal.
4. Adicione colliders simples para o corpo e ajuste-os para não prender nas rodas.
5. Adicione o script `MotorcycleController` ao objeto principal.
6. Ajuste massa, aceleração, velocidade e torque no Inspector depois dos primeiros testes.

## 3. Câmera
1. Posicione a Main Camera atrás e acima da moto.
2. Adicione `MotorcycleCameraFollow`.
3. Arraste o objeto `Motorcycle` para o campo Target.

## 4. Interface touch
1. Crie um Canvas com um EventSystem.
2. Crie botões visíveis para acelerar, ré, freio, esquerda, direita e empinar.
3. Adicione `MotorcycleHoldButton` a cada botão.
4. Arraste o objeto da moto para o campo Motorcycle.
5. Escolha a ação correta no campo Action de cada botão.

## 5. Observações importantes
- Os valores iniciais são apenas ponto de partida e exigem ajuste em testes.
- Este controlador é um protótipo simplificado de Rigidbody, não uma simulação física final de motocicleta.
- Para uma pilotagem convincente, a próxima iteração deverá usar pontos de contato das rodas, suspensão, aderência lateral, distribuição de peso e controle de equilíbrio.
- Não use modelos, marcas ou logotipos comerciais sem autorização.
- O jogo deve continuar funcionando sem internet; não adicione dependências online ao núcleo de pilotagem.
