using GraphQL.Client.Http;
using GraphQL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GraphQL;
using GraphQL.Client.Http;

namespace IV.ImageFileWatcher.Helpers {
    internal class createImageListResponse {
        public EntryParkingRecord createImageList { get; set; }
    }

    internal class EntryParkingRecord {
        public string id { get; set; }
    }

    internal class GraphQLHelper {
        public static async Task<createImageListResponse> CreateImagePath(GraphQLHttpClient graphQLClient, string fileName) {
            var createFileNameMutation = new GraphQLRequest {
                Query = @"mutation Mutation($data: ImageListCreateInput!) {
                            createImageList(data: $data) {
                            id
                            }
                        }",
                Variables = new {
                    data = new {
                        name = fileName,
                    }
                }
            };
            var resp = await graphQLClient.SendMutationAsync<createImageListResponse>(createFileNameMutation);
            return resp.Data;
        }
    }
}
