<template>
  <div class="main">
    <h2 class="header">Modify Deck</h2>
    <div class="form-container">
      <form @submit.prevent="modifyDeck">
        <textarea
          v-model="deck.deckName"
          placeholder="Deck Name"
          name="DeckName"
          id="deckname"
          rows="3"
          required
          autofocus
        ></textarea>
        <button id="submitbutton" type="submit">Submit</button>
      </form>
    </div>
  </div>
</template>

<script>
import DeckService from "../services/DeckService.js";
export default {
  data() {
    return {
      deck: {
        deckName: "",
        deckId: this.$route.params.id,
      },
    };
  },
  methods: {
    modifyDeck() {
      DeckService.modifyDeck(this.deck, this.deck.deckId )
      .then( ()=> {
        this.$router.push({name: 'home'})
      })
    },
  },
};
</script>

<style scoped>
  .main {
  }
</style>