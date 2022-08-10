<template>
  <div class="home">
    <h1>Home</h1>
    <p>Welcome to QuizThing!</p>
    <deck-list v-if="$store.state.token" />

  </div>
</template>

<script>
import CardService from '../services/CardService.js' // Temporary Addition of the card service for testing
import DeckList from '../components/DeckList.vue'
export default {
  name: "home",
  components: {
    DeckList
  },
  created() {
    CardService.getCardsByDeck(1);
  }
};
</script>
<style>
</style>
