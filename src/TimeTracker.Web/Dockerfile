FROM node:24-alpine AS build
WORKDIR /src
COPY src/TimeTracker.Web/package.json ./
RUN npm install
COPY src/TimeTracker.Web ./
RUN npm run build

FROM nginx:1.27-alpine
COPY deploy/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /src/dist /usr/share/nginx/html
EXPOSE 80
