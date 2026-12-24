<div id="top"></div>

<div align="center">

<img src="assets/header.svg" width="100%" alt="SOFTRUST DEVOPS" />

<br/>

<img src="assets/techstack.svg" width="100%" alt="Tech Stack" />

<br/>

<img src="assets/divider.svg" width="100%" alt="Divider slate-dark" />

</div>

<div><img src="assets/win-arch-top.svg" align="left" width="100%" /></div>
<table width="100%">
<tr>
<td width="2000">

Развёрнут сервис на ASP.NET Core MVC (.NET 8) в Kubernetes-кластере под управлением Rancher.

Для стенда подняты две виртуальные машины на Ubuntu 24.04 LTS с Docker 29.10: `rancher-server` (`10.97.0.123`) с контейнером Rancher и `k8s-node` (`10.97.0.78`), подключённая через Rancher Agent. Внутри `k8s-node` работает single-node кластер RKE2 `v1.37.3+rke2r1` с ролями `control-plane, etcd, worker` и встроенным Ingress-контроллером Traefik.

Приложение отдаёт строку из переменной окружения `GREETING_MESSAGE` (по умолчанию `"Hello World!"`) по GET-запросам `/` и `/hello`, а `/health` используется для liveness и readiness проб. Образ `kazinagg/softrust:1.0.0` собран через multi-stage `Dockerfile` (`sdk:8.0` -> `aspnet:8.0`), работает от non-root пользователя `app` на порту `8080`.

Helm-чарт `./helm/softrust` описывает `ConfigMap`, `Deployment`, `Service` и `Ingress`. В `Deployment` добавлена аннотация `checksum/config`, чтобы поды автоматически перезапускались при изменении `ConfigMap`.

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
├── docs/
│   └── screenshots/
│       ├── browser-health.png
│       ├── browser-hello-route.png
│       ├── browser-hello.png
│       ├── helm-deploy.png
│       └── rancher-cluster.jpg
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

<div><a href="#top"><img src="assets/win-arch-bot.svg" width="100%" /></a></div>

</td>
</tr>
</table>

<br/>

<img src="assets/divider.svg" width="100%" alt="Divider slate-dark" />

<br/>

<div><img src="assets/win-deploy-top.svg" align="left" width="100%" /></div>
<table width="100%">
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
helm install softrust ./helm/softrust -n hello --create-namespace
```

<div><a href="#top"><img src="assets/win-deploy-bot.svg" width="100%" /></a></div>

</td>
</tr>
</table>

<br/>

<img src="assets/divider.svg" width="100%" alt="Divider slate-dark" />

<br/>

<div><img src="assets/win-values-top.svg" align="left" width="100%" /></div>
<table width="100%">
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

<div><a href="#top"><img src="assets/win-values-bot.svg" width="100%" /></a></div>

</td>
</tr>
</table>

<br/>

<img src="assets/divider.svg" width="100%" alt="Divider slate-dark" />

<br/>

<div><img src="assets/win-verify-top.svg" align="left" width="100%" /></div>
<table width="100%">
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

### Кластер в Rancher

<img src="docs/screenshots/rancher-cluster.jpg" width="100%" alt="Rancher Cluster Dashboard" />

### Установка Helm-чарта и ресурсы в кластере

<img src="docs/screenshots/helm-deploy.png" width="100%" alt="Helm install and kubectl output" />

### Ответ сервиса в браузере

| `GET /` | `GET /hello` | `GET /health` |
| :---: | :---: | :---: |
| <img src="docs/screenshots/browser-hello.png" alt="GET / Hello World" /> | <img src="docs/screenshots/browser-hello-route.png" alt="GET /hello Hello World" /> | <img src="docs/screenshots/browser-health.png" alt="GET /health Healthy" /> |

<div><a href="#top"><img src="assets/win-verify-bot.svg" width="100%" /></a></div>

</td>
</tr>
</table>

<br/>

<a href="#top"><img src="assets/footer.svg" width="100%" alt="BACK TO TOP" /></a>
