# Catálogo de motocicletas

Este documento registra as motos desejadas para o GRAU EXTREME. A lista é o catálogo planejado, não uma confirmação de que todos os modelos já estejam modelados ou disponíveis no protótipo.

## Primeira moto jogável
- **Triumph Tiger Sport** — primeira moto jogável planejada. A foto enviada pelo usuário é a referência visual inicial; a geração exata ainda precisa ser confirmada.

## Motos solicitadas

### Scooters e urbanas
- Honda Biz
- Honda PCX
- Honda Pop
- Honda Bros 160

### Trail, big trail e crossover
- Yamaha XT660
- Triumph Tiger 800
- Triumph Tiger Sport (primeira moto jogável; versão exata a definir)
- Honda Sahara
- Honda Africa Twin
- Yamaha Tracer 9 GT (referência visual enviada)
- Ducati Multistrada (referência visual enviada)

### Naked e street
- Yamaha MT-07
- Yamaha MT-09
- Yamaha XJ6
- Honda Hornet 600
- Honda Hornet carburada (variante separada no catálogo)
- Honda CB1000

### Esportivas e alta performance
- BMW S1000RR
- Suzuki Hayabusa
- Kawasaki esportiva com chassi tubular verde (referência visual enviada; modelo exato a confirmar)

## Direção visual e de áudio

- Usar as fotos enviadas como referências de proporções, carenagens, faróis, rodas, banco, escapamento e acabamento.
- Criar modelos otimizados para Android, com nível de detalhe ajustado à distância da câmera.
- Buscar um som de motor característico para cada moto, não apenas trocar o volume ou o tom de um mesmo áudio.
- Diferenciar partida, marcha lenta, aceleração, troca de marcha, desaceleração e passagem em alta rotação sempre que houver material de áudio adequado.
- O áudio deve reagir à rotação do motor, acelerador, marcha e velocidade, com transições suaves e sem cortes bruscos.
- Priorizar gravações próprias ou bibliotecas de áudio licenciadas. Não reutilizar gravações protegidas sem autorização.
- Até existir autorização/licença para reproduzir marcas, logotipos e modelos comerciais, usar nomes e identidades fictícias no jogo e tratar as motos reais apenas como referência de design e som.

## Primeira moto: Tiger Sport

A Tiger Sport será a moto usada para validar a primeira experiência jogável. A implementação deve prever:

- Modelo 3D próprio, baseado na foto de referência e otimizado para Android.
- Painel/HUD inspirado no painel da versão exata, a confirmar com foto.
- Perfil de áudio exclusivo, com gravações licenciadas ou produzidas para o projeto.
- Curva de resposta de RPM e áudio ajustada ao comportamento da moto de referência.

O script `MotorcycleAudioController.cs` prepara a camada de reprodução: loop do motor, partida, troca de marcha e desaceleração. Ele precisa receber arquivos de áudio adequados no Inspector; não inclui gravações reais nem gera o som por conta própria.

## Estado de produção

Todas as motos acima estão **planejadas**. Nenhuma deve ser considerada modelada, integrada ou testada no Unity apenas por constar neste catálogo.

## Próximas decisões

1. Definir a geração/versão exata da Tiger Sport usada como referência.
2. Confirmar o modelo exato da Kawasaki da terceira foto.
3. Receber fotos dos painéis para planejar os instrumentos e indicadores.
4. Criar versões fictícias e otimizadas dos modelos 3D.
5. Obter ou produzir referências de áudio licenciadas para cada tipo de motor.
