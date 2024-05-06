https://github.com/MichalLytek/type-graphql/tree/master/examples/middlewares-custom-decorators



--production
docker build . -t us-central1-docker.pkg.dev/iv-cloud/cardbayin/api-core
docker push us-central1-docker.pkg.dev/iv-cloud/cardbayin/api-core
gcloud run deploy cardbayin-api-core --region us-central1 --image us-central1-docker.pkg.dev/iv-cloud/cardbayin/api-core --project=iv-cloud --port 4000 --vpc-connector default --add-cloudsql-instances=iv-cloud:us-central1:production --min-instances 1  --env-vars-file cloudrun.yaml

-- staging
docker build . -t us-central1-docker.pkg.dev/iv-cloud/cardbayin/api-core-staging
docker push us-central1-docker.pkg.dev/iv-cloud/cardbayin/api-core-staging
gcloud run deploy cardbayin-api-core-staging --region us-central1 --image us-central1-docker.pkg.dev/iv-cloud/cardbayin/api-core-staging --project=iv-cloud --port 4000 --vpc-connector default --add-cloudsql-instances=iv-cloud:us-central1:production --min-instances 0  --env-vars-file cloudrun.staging.yaml


-- creating default serverless connector
gcloud compute networks vpc-access connectors create default --network default --region us-central1 --range 10.10.0.0/28
gcloud compute networks vpc-access connectors describe default --region us-central1


gcloud auth login
gcloud config set project iv-cloud

db root
clmep1jl3000008mt8h66b6vx

