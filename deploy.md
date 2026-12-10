

## uso de dir-to-md.sh

```bash
bash dir-to-md.sh ./assets simulacro-ficct-ejemplo.md --allow-sensitive
```


## format with prettier
```bash
npx prettier --write "**/*.{js,ts,tsx,json,css}"
```


## limpieza docker
- df -h


- ver espacio usado
```bash
docker system df
```

- ver mas detalle
```bash
docker system df -v
```

- check my disk
```bash
sudo du -h --max-depth=1 /home/walter 2>/dev/null | sort -h
```

- cache
```bash
docker builder du
```
- eliminar cache
```bash
docker builder prune
```

- ver que se eliminara con `docker image prune`
```bash
docker images -f dangling=true
```
```bash
docker image prune
```











# construir

```bash
export DOCKERHUB_USER=wwov
export BACKEND_IMAGE="$DOCKERHUB_USER/fashionstore-backend:v2.0.1"
export FRONTEND_IMAGE="$DOCKERHUB_USER/fashionstore-frontend-web:v2.0.1"
```

```bash
docker compose -f docker-compose.build.yml build
```

```bash
docker login
```

Publica las imágenes usando las variables exportadas:

```bash
docker push "$BACKEND_IMAGE"
docker push "$FRONTEND_IMAGE"
```
