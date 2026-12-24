<div id="top"></div>

<div align="center">

<img src="assets/header.svg" width="100%" alt="SOFTRUST DEVOPS" />

<br/>

<img src="assets/techstack.svg" width="100%" alt="Tech Stack" />

<br/>

<img src="assets/divider.svg" width="100%" alt="Divider slate-dark" />

</div>

<table width="100%">
<tr>
<td width="100%" align="center">
<img src="assets/win-arch-top.svg" width="100%" />
</td>
</tr>
<tr>
<td width="2000">

Развёрнут сервис на **ASP.NET Core MVC (.NET 8)** в Kubernetes-кластере под управлением **Rancher**.

- **Инфраструктура:** 2 VM (Ubuntu 24.04 LTS, Docker 29.10) — `rancher-server` (`10.97.0.123`) и `k8s-node` (`10.97.0.78`).
- **Кластер:** single-node RKE2 (`v1.37.3+rke2r1`, роли `control-plane, etcd, worker`), подключённый через Rancher Agent, с Ingress-контроллером Traefik.
- **Приложение:** GET-эндпоинты `/` и `/hello` возвращают строку из переменной окружения `GREETING_MESSAGE` (по умолчанию `"Hello World!"`), `/health` используется для liveness/readiness проб.
- **Контейнер:** multi-stage `Dockerfile` (`sdk:8.0` -> `aspnet:8.0`), non-root `USER app`, порт `8080`, образ `kazinagg/softrust:1.0.0`.
- **Helm-чарт:** шаблонизированные `ConfigMap`, `Deployment`, `Service`, `Ingress` с `checksum/config` для автоматического перезапуска подов при изменении конфигурации.

```text
.
├── app/
│   ├── Controllers/
│   │   └── HomeController.cs
│   ├── .dockerignore
│   ├── appsettings.json
│   ├── Dockerfile
│   ├── HelloApp.csproj
│   └── Program.cs
├── helm/
│   └── softrust/
│       ├── Chart.yaml
│       ├── values.yaml
│       └── templates/
│           ├── _helpers.tpl
│           ├── configmap.yaml
│           ├── deployment.yaml
│           ├── ingress.yaml
│           └── service.yaml
├── assets/
├── .gitignore
└── README.md
```

</td>
</tr>
<tr>
<td width="100%" align="center">
<img src="assets/win-arch-bot.svg" width="100%" />
</td>
</tr>
</table>

<table width="100%">
<tr>
<td width="100%" align="center">
<img src="assets/win-deploy-top.svg" width="100%" />
</td>
</tr>
<tr>
<td width="2000">

### Сборка и публикация Docker-образа

```bash
cd app
docker build -t kazinagg/softrust:1.0.0 .
docker run --rm -p 8080:8080 kazinagg/softrust:1.0.0
docker push kazinagg/softrust:1.0.0
```

### Проверка и установка Helm-чарта

```bash
helm lint ./helm/softrust
helm template softrust ./helm/softrust
helm install softrust ./helm/softrust --namespace hello --create-namespace
```

</td>
</tr>
<tr>
<td width="100%" align="center">
<img src="assets/win-deploy-bot.svg" width="100%" />
</td>
</tr>
</table>

<table width="100%">
<tr>
<td width="100%" align="center">
<img src="assets/win-values-top.svg" width="100%" />
</td>
</tr>
<tr>
<td width="2000">

| Параметр | Значение по умолчанию | Описание |
| --- | --- | --- |
| `replicaCount` | `2` | Количество реплик Deployment |
| `image.repository` | `kazinagg/softrust` | Репозиторий образа |
| `image.tag` | `"1.0.0"` | Тег образа |
| `containerPort` | `8080` | Порт контейнера ASP.NET Core 8 |
| `config.greetingMessage` | `"Hello World!"` | Значение `GREETING_MESSAGE` в ConfigMap |
| `service.type` | `ClusterIP` | Тип Kubernetes Service |
| `service.port` | `80` | Внешний порт Service |
| `ingress.className` | `traefik` | Ingress-контроллер кластера RKE2 |
| `ingress.host` | `hello.10.97.0.78.nip.io` | Хост маршрутизации |

</td>
</tr>
<tr>
<td width="100%" align="center">
<img src="assets/win-values-bot.svg" width="100%" />
</td>
</tr>
</table>

<table width="100%">
<tr>
<td width="100%" align="center">
<img src="assets/win-verify-top.svg" width="100%" />
</td>
</tr>
<tr>
<td width="2000">

| Эндпоинт | Ответ | Код |
| --- | --- | --- |
| `GET /` | `Hello World!` | `200 OK` |
| `GET /hello` | `Hello World!` | `200 OK` |
| `GET /health` | `Healthy` | `200 OK` |

```bash
kubectl get nodes
helm list -n hello
kubectl get pods,svc,cm,ingress -n hello
curl -i http://hello.10.97.0.78.nip.io/
```

</td>
</tr>
<tr>
<td width="100%" align="center">
<img src="assets/win-verify-bot.svg" width="100%" />
</td>
</tr>
</table>

<br/>

<a href="#top"><img src="assets/footer.svg" width="100%" alt="BACK TO TOP" /></a>
