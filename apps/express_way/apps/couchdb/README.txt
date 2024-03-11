docker build . -t us-central1-docker.pkg.dev/iv-cloud/restaurant/api-core
docker push us-central1-docker.pkg.dev/iv-cloud/restaurant/api-core
gcloud run deploy restaurant-api-core --region us-central1 --image us-central1-docker.pkg.dev/iv-cloud/restaurant/api-core --project=iv-cloud --port 4000 --vpc-connector default --add-cloudsql-instances=iv-cloud:us-central1:production --min-instances 1  --env-vars-file cloudrun.yaml


gcloud filestore instances create iv-cloud-instance \
    --project=iv-cloud \
    --zone=us-central1-a \
    --tier=STANDARD \
    --file-share=name="ntc_couchdb",capacity=1TB \
    --network=name="default"

docker pull couchdb:latest
docker tag couchdb:latest us-central1-docker.pkg.dev/iv-cloud/tollgate/ntc-couchdb:latest
docker push us-central1-docker.pkg.dev/iv-cloud/tollgate/ntc-couchdb:latest
gcloud run deploy ntc-couchdb \
  --project=iv-cloud \
  --region us-central1 \
  --image us-central1-docker.pkg.dev/iv-cloud/tollgate/ngathaingchaung_couchdb:latest \
  --port 5984 \
  --cpu=1 \
  --memory=2Gi \
  --vpc-connector default \
  --add-cloudsql-instances=iv-cloud-instance \
  --min-instances 1 \
  --mount=type=bind,source=iv-cloud-instance,target=/mnt/couchdb  \
  --env-vars-file env-vars.yaml

gcloud run deploy ntc-couchdb \
  --project=iv-cloud \
  --region us-central1 \
  --image us-central1-docker.pkg.dev/iv-cloud/tollgate/ntc-couchdb:latest \
  --port 5984 \
  --vpc-connector default \
  --add-cloudsql-instances=iv-cloud-instance \
  --min-instances 1 \
  --mount=type=bind,source=iv-cloud-instance,target=/mnt/couchdb
  --env-vars-file env-vars.yaml

