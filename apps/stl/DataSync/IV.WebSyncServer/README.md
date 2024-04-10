docker build -t us-central1-docker.pkg.dev/iv-cloud/saysaing/datasync:latest .

docker push us-central1-docker.pkg.dev/iv-cloud/saysaing/datasync:latest

gcloud run deploy datasync --region us-central1 --image us-central1-docker.pkg.dev/iv-cloud/saysaing/datasync:latest --project=iv-cloud --port 80 --vpc-connector default --add-cloudsql-instances=iv-cloud:us-central1:iv-cloud --env-vars-file env-vars.yaml

gcloud config set project iv-cloud
gcloud auth configure-docker us-central1-docker.pkg.dev

gcloud compute networks vpc-access connectors create saysaing-connector --network default --region us-central1 --range 10.10.1.0/28
gcloud compute networks vpc-access connectors describe saysaing-connector --region us-central1

db root password
wzeV6wivqKwGmEnT

db root prod
EcK5oxJFXncjSCDGPvVvB7dX

npx ts-node prisma/seed.ts
