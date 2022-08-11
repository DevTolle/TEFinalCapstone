<template>
  <div class="home">
    <h1>Home</h1>
    <p>Welcome to QuizProduct!</p>
    <deck-list v-if="$store.state.token" />

    <button v-on:click="goToAddDeck"
        type="button"
        class="btn btn-primary">
        Add a Deck
      </button>
  </div>
</template>

<script>
import DeckList from '../components/DeckList.vue'
export default {
  name: "home",
  components: {
    DeckList
  },
  methods: {
    goToAddDeck(){
      this.$router.push({ name: "addDeck"});
    }
  }
};
</script>
<style>

.home{
  background: #eae2b7;
}
</style>
