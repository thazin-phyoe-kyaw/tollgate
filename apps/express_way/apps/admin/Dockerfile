FROM node:18 AS BUILD_IMAGE

ENV NODE_OPTIONS=--max_old_space_size=1536

RUN date
RUN apt-get -y update
RUN apt-get -y install git

WORKDIR /usr/src/app

COPY entrypoint.sh /entrypoint.sh
RUN chmod +x /entrypoint.sh
ADD . .
ENTRYPOINT ["/entrypoint.sh"]
COPY ["package.json", "yarn.lock", "./"]
RUN yarn
COPY . .
RUN yarn build

COPY .env ./dist/.env
COPY env.sh ./dist/env.sh
COPY wait-for ./dist/wait-for
COPY start.sh ./dist/start.sh

FROM nginx:alpine
ENV NODE_ENV=production
WORKDIR /usr/share/nginx/html
COPY --from=BUILD_IMAGE /usr/src/app/dist .
COPY nginx/nginx.conf /etc/nginx/conf.d/default.conf
RUN apk add --no-cache bash
RUN chmod +x env.sh
RUN chmod +x wait-for
RUN chmod +x start.sh
CMD ["/bin/bash", "-c", "/usr/share/nginx/html/env.sh && nginx -g \"daemon off;\""]
# CMD ["nginx",  "-g", "daemon off;"]
#CMD ["/bin/bash", "-c", "/usr/share/nginx/html/start.sh"]