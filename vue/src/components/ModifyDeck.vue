<template>
  <div class="main-modify-card">
    <h2 class="header">Modify Deck</h2>

    <!-- <br /> -->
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
  .main-modify-card{
    background-color: yellow;
    width: 100%;
    height:100vw;

    align-items: center;
    /* width: 100vh; */
    
  }
</style>