import { Resolver, Subscription, Root, Mutation, Arg, PubSubEngine, PubSub } from "type-graphql";

@Resolver()
class MySubscriptionResolver {
  // Example subscription that emits a number every second
  @Subscription(() => Number, { topics: "NUMBERS" })
  newNumber(@Root() number: number): number {
    return number;
  }

  @Mutation(() => Number)
  async createnumber(@PubSub() pubSub: PubSubEngine) {
    const number = Math.floor(Math.random() * 100);
    pubSub.publish("NUMBERS", number);
    return number;
  }
}

export default MySubscriptionResolver;
// Remember to publish to the 'NUMBERS' topic to trigger the subscription.
