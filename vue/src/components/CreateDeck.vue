<template>
  <div class=form-container>
    <form v-on:submit.prevent="submitDeck('name')">
    <h1>Add A Deck</h1>
    <input
      type="text"
      class="form-control"
      placeholder="Deck Name"
      v-model="deck.DeckName"
      required
      autofocus
    />
    <input type="submit" value="Submit" />
    </form>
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
        if (r.status == 201) {
          this.$router.push('home');
        }
      });
    },
  },
};
</script>

<style>
</style>