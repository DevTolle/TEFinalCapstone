<template>
  <div class="home">
    <h1>Welcome to QuizProduct!</h1>
    <!-- <p>Welcome to QuizProduct!</p> -->
    <deck-list v-if="$store.state.token" />

    <!-- <button v-on:click="goToAddDeck"
        type="button"
        class="btn-primary"
        v-if="$store.state.token">
        Add a Deck
      </button> -->
  </div>
</template>

<script>
import DeckList from '../components/DeckList.vue'
export default {
  name: "home",
  components: {
    DeckList
  },
  // methods: {
  //   goToAddDeck(){
  //     this.$router.push({ name: "addDeck"});
  //   }
  // }
};
</script>
<style>

.home{
  background-color:#FAD397;
  padding: 2rem 4rem;
  height: 100%;
  
  width: 100vw;
  /* margin: 4rem; */
  overflow: hidden;


}

.home > h1 {
  display: flex;
  justify-content: center;
  margin-bottom: 4rem;
  font-family: 'DynaPuff'
}

.container > .class > h1 {
  background: black;
  margin-bottom: 10px;
}
</style>
