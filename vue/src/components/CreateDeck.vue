<template>
  <div>
    <h1>Add A Deck</h1>
    <input
      type="text"
      class="form-control"
      placeholder="Deck Name"
      v-model="deck.DeckName"
      required
      autofocus
    />
    <button v-on:click="submitDeck('name')">Submit</button>
  </div>
</template>

<script>
import DeckService from "../services/DeckService.js";

export default {
  name: "CreateDeck",
  components: {},
  data() {
    return {
      deck: {
        DeckName: ""
      },
      invalidCredentials: false,
      networkError: false,
    };
  },
  methods: {
    submitDeck() {
        console.log(this.deck);
      DeckService.createDeck(this.deck).then((r) => {
        if (r.status == 200) {
          console.log("Success");
        } else {
          console.log(r);
        }
      });
    },
  },
};
</script>

<style>
</style>